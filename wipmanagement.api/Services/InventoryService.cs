using Microsoft.EntityFrameworkCore;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Models;
using wipmanagement.api.Data;

namespace wipmanagement.api.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly INotificationService _notificationService;
        private readonly Microsoft.Extensions.Logging.ILogger<InventoryService> _logger;

        public InventoryService(ApplicationDbContext context, INotificationService notificationService, Microsoft.Extensions.Logging.ILogger<InventoryService> logger)
        {
            _context = context;
            _notificationService = notificationService;
            _logger = logger;
        }

        // Backwards-compatible constructor for tests and callers that don't provide ILogger
        public InventoryService(ApplicationDbContext context, INotificationService notificationService)
            : this(context, notificationService, Microsoft.Extensions.Logging.Abstractions.NullLogger<InventoryService>.Instance)
        {
        }

        public async Task<WipInventoryDto> CheckInAsync(int productId, int rackId, int quantity, int employeeId)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be positive", nameof(quantity));

            var wip = await _context.WipInventories.FirstOrDefaultAsync(w => w.ProductId == productId && w.RackId == rackId);
            if (wip == null)
            {
                wip = new WipInventory { ProductId = productId, RackId = rackId, Quantity = quantity, LastUpdated = DateTime.UtcNow };
                _context.WipInventories.Add(wip);
            }
            else
            {
                wip.Quantity += quantity;
                wip.LastUpdated = DateTime.UtcNow;
                _context.WipInventories.Update(wip);
            }

            var rack = await _context.Racks.FindAsync(rackId);
            if (rack == null) throw new InvalidOperationException("Rack not found");
            var available = rack.Capacity - rack.Occupied;
            if (quantity > available)
            {
                throw new InvalidOperationException($"Rack {rack.RackCode} has only {available} space available.");
            }
            rack.Occupied += quantity;
            _context.Racks.Update(rack);

            var checkin = new CheckIn { WipInventory = wip, Quantity = quantity, Timestamp = DateTime.UtcNow, EmployeeId = employeeId };
            _context.CheckIns.Add(checkin);

            var audit = new AuditHistory { Action = "CheckIn", Timestamp = DateTime.UtcNow, EmployeeId = employeeId, Details = $"Checked in {quantity} for product {productId} to rack {rackId}" };
            _context.AuditHistories.Add(audit);

            await _context.SaveChangesAsync();
            _logger.LogDebug("WipInventory saved: {WipInventoryId}", wip.WipInventoryId);

            // Create notification for Admin (best-effort, do not fail main operation)
            try
            {
                var product = await _context.Products.FindAsync(productId);
                var rackInfo = await _context.Racks.FindAsync(rackId);
                var employee = await _context.Employees.FindAsync(employeeId);

                var title = "CheckIn";
                var message = $"Employee {employee?.EmployeeCode} checked in {quantity} for Product {product?.ProductCode} to Rack {rackInfo?.RackCode}.";

                var notifDto = new DTOs.NotificationCreateDto
                {
                    ActorEmployeeId = employeeId,
                    RecipientRole = "Admin",
                    Title = title,
                    Message = message
                };

                await _notificationService.CreateAsync(notifDto);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to create check-in notification (non-fatal)");
            }

            return new WipInventoryDto { WipInventoryId = wip.WipInventoryId, ProductId = wip.ProductId, RackId = wip.RackId, Quantity = wip.Quantity, LastUpdated = wip.LastUpdated };
        }

        public async Task<WipInventoryDto> CheckOutAsync(int wipInventoryId, int quantity, int employeeId)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity must be positive", nameof(quantity));
            // Do not modify inventory here. Create a pending checkout request and notify admins.
            var wip = await _context.WipInventories.FindAsync(wipInventoryId);
            if (wip == null) throw new InvalidOperationException("Inventory not found");

            // Reject if requested quantity exceeds current inventory
            if (quantity > wip.Quantity) throw new ArgumentException("Requested quantity exceeds current inventory", nameof(quantity));

            var checkout = new CheckOut { WipInventoryId = wipInventoryId, Quantity = quantity, Timestamp = DateTime.UtcNow, EmployeeId = employeeId, Status = "Pending" };
            _context.CheckOuts.Add(checkout);

            var audit = new AuditHistory { Action = "CheckOutRequested", Timestamp = DateTime.UtcNow, EmployeeId = employeeId, Details = $"Requested checkout of {quantity} from inventory {wipInventoryId}" };
            _context.AuditHistories.Add(audit);

            await _context.SaveChangesAsync();

            _logger.LogInformation("Checkout Requested - InventoryId: {WipInventoryId}, Quantity: {Quantity}, EmployeeId: {EmployeeId}", wipInventoryId, quantity, employeeId);

            // Create notification for admins (no specific employee assigned). Best-effort: do not fail checkout.
            try
            {
                var employee = await _context.Employees.FindAsync(employeeId);
                var product = await _context.Products.FindAsync(wip.ProductId);
                var title = "New Checkout Request";
                var humanMessage = $"EmployeeId: {employee?.EmployeeId}\nEmployee: {employee?.Name ?? "Unknown"}\nProductCode: {product?.ProductCode ?? "Unknown"}\nProduct: {product?.Name ?? "Unknown"}\nQuantity: {quantity}\nDate: {DateTime.UtcNow:u}\nStatus: Pending";

                // Append metadata so the existing Notification page can render Approve/Reject actions.
                var meta = new {
                    checkoutId = checkout.CheckOutId,
                    approveUrl = $"/api/Inventory/checkout/approve/{checkout.CheckOutId}",
                    rejectUrl = $"/api/Inventory/checkout/reject/{checkout.CheckOutId}"
                };
                var metaJson = System.Text.Json.JsonSerializer.Serialize(meta);
                var message = humanMessage + "\n|META: " + metaJson;

                var notifDto = new DTOs.NotificationCreateDto
                {
                    ActorEmployeeId = employeeId,
                    CheckOutId = checkout.CheckOutId,
                    RecipientRole = "Admin",
                    Title = title,
                    Message = message
                };

                await _notificationService.CreateAsync(notifDto);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to create checkout notification (non-fatal)");
            }

            return new WipInventoryDto { WipInventoryId = wip.WipInventoryId, ProductId = wip.ProductId, RackId = wip.RackId, Quantity = wip.Quantity, LastUpdated = wip.LastUpdated };
        }

        public async Task<bool> ApproveCheckOutAsync(int checkOutId, int adminEmployeeId)
        {
            // Transactional approval: reduce inventory, update checkout status, audit, notify employee
            Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? tx = null;
            try
            {
                tx = await _context.Database.BeginTransactionAsync();
            }
            catch (InvalidOperationException)
            {
                // In-memory provider or others may not support transactions in tests; proceed without explicit transaction.
                tx = null;
            }

            var checkout = await _context.CheckOuts.FindAsync(checkOutId);
            if (checkout == null) return false;
            if (!string.Equals(checkout.Status, "Pending", StringComparison.OrdinalIgnoreCase)) return false;

            var wip = await _context.WipInventories.FindAsync(checkout.WipInventoryId);
            if (wip == null) return false;

            if (wip.Quantity < checkout.Quantity) return false; // cannot approve due to insufficient quantity

            wip.Quantity -= checkout.Quantity;
            wip.LastUpdated = DateTime.UtcNow;
            _context.WipInventories.Update(wip);

            var rack = await _context.Racks.FindAsync(wip.RackId);
            if (rack == null) return false;
            rack.Occupied -= checkout.Quantity;
            if (rack.Occupied < 0) rack.Occupied = 0;
            _context.Racks.Update(rack);

            checkout.Status = "Approved";
            _context.CheckOuts.Update(checkout);

            var audit = new AuditHistory { Action = "CheckOutApproved", Timestamp = DateTime.UtcNow, EmployeeId = adminEmployeeId, Details = $"Approved checkout {checkout.CheckOutId} for inventory {checkout.WipInventoryId}, qty {checkout.Quantity}" };
            _context.AuditHistories.Add(audit);

            await _context.SaveChangesAsync();
            if (tx != null)
            {
                await tx.CommitAsync();
                await tx.DisposeAsync();
            }

            _logger.LogInformation("Checkout Approved - CheckOutId: {CheckOutId}, InventoryId: {WipInventoryId}, Quantity: {Quantity}, AdminEmployeeId: {AdminId}", checkout.CheckOutId, checkout.WipInventoryId, checkout.Quantity, adminEmployeeId);

            // Notify employee (best-effort, do not fail approval if notification fails)
            try
            {
                var employee = await _context.Employees.FindAsync(checkout.EmployeeId);
                var product = await _context.Products.FindAsync(wip.ProductId);
                var title = "Check-Out Request Approved";
                var message = $"Your checkout request has been Approved. Product: {product?.ProductCode ?? "Unknown"} Quantity: {checkout.Quantity}";

                var notifDto = new DTOs.NotificationCreateDto
                {
                    ActorEmployeeId = adminEmployeeId,
                    RecipientEmployeeId = checkout.EmployeeId,
                    RecipientRole = "Employee",
                    CheckOutId = checkout.CheckOutId,
                    Title = title,
                    Message = message
                };

                await _notificationService.CreateAsync(notifDto);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to create approval notification (non-fatal)");
            }

            // Update admin notification (mark processed)
            Notification? adminNotif = null;
            try
            {
                adminNotif = await _context.Notifications.FirstOrDefaultAsync(n => n.CheckOutId == checkout.CheckOutId && (n.RecipientRole == "Admin" || string.IsNullOrEmpty(n.RecipientRole)));
                if (adminNotif != null)
                {
                    adminNotif.Status = "Approved";
                    adminNotif.IsRead = true;
                    _context.Notifications.Update(adminNotif);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update admin notification after approval (non-fatal)");
            }

            // Build and return updated notification DTO
            var resultDto = new DTOs.NotificationResponseDto
            {
                NotificationId = adminNotif?.NotificationId ?? 0,
                CheckOutId = checkout.CheckOutId,
                EmployeeId = checkout.EmployeeId,
                EmployeeName = (await _context.Employees.FindAsync(checkout.EmployeeId))?.Name,
                Quantity = checkout.Quantity,
                Status = checkout.Status,
                Title = adminNotif?.Title ?? string.Empty,
                Message = adminNotif?.Message ?? string.Empty,
                Timestamp = adminNotif?.Timestamp ?? DateTime.UtcNow,
                IsRead = adminNotif?.IsRead ?? false
            };

            return true;
        }

        public async Task<bool> RejectCheckOutAsync(int checkOutId, int adminEmployeeId)
        {
            var checkout = await _context.CheckOuts.FindAsync(checkOutId);
            if (checkout == null) return false;
            if (!string.Equals(checkout.Status, "Pending", StringComparison.OrdinalIgnoreCase)) return false;

            checkout.Status = "Rejected";
            _context.CheckOuts.Update(checkout);

            var audit = new AuditHistory { Action = "CheckOutRejected", Timestamp = DateTime.UtcNow, EmployeeId = adminEmployeeId, Details = $"Rejected checkout {checkout.CheckOutId} for inventory {checkout.WipInventoryId}, qty {checkout.Quantity}" };
            _context.AuditHistories.Add(audit);


            await _context.SaveChangesAsync();

            _logger.LogInformation("Checkout Rejected - CheckOutId: {CheckOutId}, InventoryId: {WipInventoryId}, Quantity: {Quantity}, AdminEmployeeId: {AdminId}", checkout.CheckOutId, checkout.WipInventoryId, checkout.Quantity, adminEmployeeId);

            // Notify employee (best-effort)
            try
            {
                var employee = await _context.Employees.FindAsync(checkout.EmployeeId);
                var wip = await _context.WipInventories.FindAsync(checkout.WipInventoryId);
                var product = wip == null ? null : await _context.Products.FindAsync(wip.ProductId);
                var title = "Check-Out Request Rejected";
                var message = "Your checkout request has been Rejected.";

                var notifDto = new DTOs.NotificationCreateDto
                {
                    ActorEmployeeId = adminEmployeeId,
                    RecipientEmployeeId = checkout.EmployeeId,
                    RecipientRole = "Employee",
                    CheckOutId = checkout.CheckOutId,
                    Title = title,
                    Message = message
                };

                await _notificationService.CreateAsync(notifDto);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to create rejection notification (non-fatal)");
            }

            // Update admin notification (mark processed)
            Notification? adminNotif = null;
            try
            {
                adminNotif = await _context.Notifications.FirstOrDefaultAsync(n => n.CheckOutId == checkout.CheckOutId && (n.RecipientRole == "Admin" || string.IsNullOrEmpty(n.RecipientRole)));
                if (adminNotif != null)
                {
                    adminNotif.Status = "Rejected";
                    adminNotif.IsRead = true;
                    _context.Notifications.Update(adminNotif);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update admin notification after rejection (non-fatal)");
            }

            var resultDto = new DTOs.NotificationResponseDto
            {
                NotificationId = adminNotif?.NotificationId ?? 0,
                CheckOutId = checkout.CheckOutId,
                EmployeeId = checkout.EmployeeId,
                EmployeeName = (await _context.Employees.FindAsync(checkout.EmployeeId))?.Name,
                Quantity = checkout.Quantity,
                Status = checkout.Status,
                Title = adminNotif?.Title ?? string.Empty,
                Message = adminNotif?.Message ?? string.Empty,
                Timestamp = adminNotif?.Timestamp ?? DateTime.UtcNow,
                IsRead = adminNotif?.IsRead ?? false
            };

            return true;
        }

        public async Task<IEnumerable<WipInventoryDto>> GetAllAsync()
        {
            var list = await _context.WipInventories
                .Where(w => !w.IsDeleted)
                .Include(w => w.Product)
                .Include(w => w.Rack)
                    .ThenInclude(r => r.Warehouse)
                .ToListAsync();

            return list.Select(w => new WipInventoryDto
            {
                WipInventoryId = w.WipInventoryId,
                ProductId = w.ProductId,
                ProductName = w.Product?.Name ?? string.Empty,
                ProductCode = w.Product?.ProductCode ?? string.Empty,
                ProductStatus = w.Product?.Status ?? string.Empty,
                RackId = w.RackId,
                RackCode = w.Rack?.RackCode ?? string.Empty,
                WarehouseName = w.Rack?.Warehouse?.Name ?? string.Empty,
                RackCapacity = w.Rack?.Capacity ?? 0,
                RackOccupied = w.Rack?.Occupied ?? 0,
                // New fields expected by frontend
                Capacity = w.Rack?.Capacity ?? 0,
                Occupied = w.Rack?.Occupied ?? 0,
                Available = (w.Rack?.Capacity ?? 0) - (w.Rack?.Occupied ?? 0),
                Status = w.Product?.Status ?? string.Empty,
                Quantity = w.Quantity,
                LastUpdated = w.LastUpdated
            });
        }

        public async Task<WipInventoryDto> CreateInventoryAsync(int productId, int rackId, int quantity)
        {
            if (quantity < 0) throw new ArgumentException("Quantity cannot be negative", nameof(quantity));

            var product = await _context.Products.FindAsync(productId);
            if (product == null || product.IsDeleted) throw new InvalidOperationException("Product not found");

            var rack = await _context.Racks.FindAsync(rackId);
            if (rack == null || rack.IsDeleted) throw new InvalidOperationException("Rack not found");

            var wip = new WipInventory { ProductId = productId, RackId = rackId, Quantity = quantity, LastUpdated = DateTime.UtcNow };
            _context.WipInventories.Add(wip);
            var available = rack.Capacity - rack.Occupied;
            if (quantity > available)
            {
                throw new InvalidOperationException($"Rack {rack.RackCode} has only {available} space available.");
            }
            rack.Occupied += quantity;
            _context.Racks.Update(rack);

            await _context.SaveChangesAsync();

            return new WipInventoryDto { WipInventoryId = wip.WipInventoryId, ProductId = wip.ProductId, RackId = wip.RackId, Quantity = wip.Quantity, LastUpdated = wip.LastUpdated };
        }

        public async Task<WipInventoryDto?> GetByIdAsync(int id)
        {
            var w = await _context.WipInventories.FindAsync(id);
            if (w == null || w.IsDeleted) return null;
            return new WipInventoryDto { WipInventoryId = w.WipInventoryId, ProductId = w.ProductId, RackId = w.RackId, Quantity = w.Quantity, LastUpdated = w.LastUpdated };
        }

        public async Task<WipInventoryDto> UpdateInventoryAsync(int id, int quantity)
        {
            if (quantity < 0) throw new ArgumentException("Quantity cannot be negative", nameof(quantity));
            var w = await _context.WipInventories.FindAsync(id);
            if (w == null || w.IsDeleted) throw new InvalidOperationException("Inventory not found");

            // adjust rack occupancy based on difference
            var rack = await _context.Racks.FindAsync(w.RackId);
            if (rack == null || rack.IsDeleted) throw new InvalidOperationException("Rack not found");

            var diff = quantity - w.Quantity;
            if (rack.Occupied + diff < 0)
            {
                throw new InvalidOperationException($"Rack {rack.RackCode} occupied quantity become negetive.");
            }
                if (rack.Occupied + diff > rack.Capacity)
            {
                throw new InvalidOperationException($"Rack {rack.RackCode} capacity exceeded.");
            }
            w.Quantity = quantity;
            w.LastUpdated = DateTime.UtcNow;
            _context.WipInventories.Update(w);

            rack.Occupied += diff;
            if (rack.Occupied < 0) rack.Occupied = 0;
            _context.Racks.Update(rack);

            await _context.SaveChangesAsync();

            return new WipInventoryDto { WipInventoryId = w.WipInventoryId, ProductId = w.ProductId, RackId = w.RackId, Quantity = w.Quantity, LastUpdated = w.LastUpdated };
        }

        public async Task<bool> SoftDeleteInventoryAsync(int id)
        {
            var w = await _context.WipInventories.FindAsync(id);
            if (w == null) return false;
            w.IsDeleted = true;
            _context.WipInventories.Update(w);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
