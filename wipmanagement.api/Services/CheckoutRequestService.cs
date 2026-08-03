using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Models;

namespace wipmanagement.api.Services
{
    public class CheckoutRequestService : ICheckoutRequestService
    {
        private readonly ICheckoutRequestRepository _checkoutRepo;
        private readonly IWipInventoryRepository _wipRepo;
        private readonly IRackRepository _rackRepo;
        private readonly INotificationService _notificationService;
        private readonly IProductRepository _productRepo;
        private readonly IEmployeeRepository _employeeRepo;

        public CheckoutRequestService(ICheckoutRequestRepository checkoutRepo,
                                      IWipInventoryRepository wipRepo,
                                      IRackRepository rackRepo,
                                      INotificationService notificationService,
                                      IProductRepository productRepo,
                                      IEmployeeRepository employeeRepo)
        {
            _checkoutRepo = checkoutRepo;
            _wipRepo = wipRepo;
            _rackRepo = rackRepo;
            _notificationService = notificationService;
            _productRepo = productRepo;
            _employeeRepo = employeeRepo;
        }

        public async Task<CheckoutRequestDto> CreateRequestAsync(CreateCheckoutRequestDto dto)
        {
            var wip = await _wipRepo.GetByIdAsync(dto.InventoryId);
            if (wip == null) throw new InvalidOperationException("Inventory not found");

            var request = new CheckoutRequest
            {
                InventoryId = dto.InventoryId,
                EmployeeId = dto.EmployeeId,
                Quantity = dto.Quantity,
                Reason = dto.Reason,
                RequestedDate = DateTime.UtcNow,
                Status = CheckoutRequestStatus.Pending
            };

            await _checkoutRepo.AddAsync(request);
            await _checkoutRepo.SaveChangesAsync();

            // Notify Admin
            var employee = await _employeeRepo.GetByIdAsync(dto.EmployeeId);
            var product = await _productRepo.GetByIdAsync(wip.ProductId);
            var rack = await _rackRepo.GetByIdAsync(wip.RackId);

            var title = "Checkout Requested";
            var message = $"Employee {employee?.EmployeeCode} requested checkout of {dto.Quantity} for Product {product?.ProductCode} from Rack {rack?.RackCode}.";

            await _notificationService.CreateNotificationAsync(new Models.Notification
            {
                Title = title,
                Message = message,
                RecipientRole = "Admin",
                Timestamp = DateTime.UtcNow
            });

            return new CheckoutRequestDto
            {
                CheckoutRequestId = request.CheckoutRequestId,
                InventoryId = request.InventoryId,
                EmployeeId = request.EmployeeId,
                Quantity = request.Quantity,
                Status = request.Status,
                RequestedDate = request.RequestedDate,
                Reason = request.Reason
            };
        }

        public async Task<IEnumerable<CheckoutRequestDto>> GetPendingRequestsAsync()
        {
            var list = await _checkoutRepo.GetPendingAsync();
            return list.Select(r => new CheckoutRequestDto
            {
                CheckoutRequestId = r.CheckoutRequestId,
                InventoryId = r.InventoryId,
                EmployeeId = r.EmployeeId,
                Quantity = r.Quantity,
                Status = r.Status,
                RequestedDate = r.RequestedDate,
                ApprovedBy = r.ApprovedBy,
                ApprovedDate = r.ApprovedDate,
                Reason = r.Reason
            });
        }

        public async Task<CheckoutRequestDto> ApproveRequestAsync(int requestId, int approvedBy)
        {
            var req = await _checkoutRepo.GetByIdAsync(requestId);
            if (req == null) throw new InvalidOperationException("Request not found");
            if (req.Status != CheckoutRequestStatus.Pending) throw new InvalidOperationException("Request is not pending");

            var wip = await _wipRepo.GetByIdAsync(req.InventoryId);
            if (wip == null) throw new InvalidOperationException("Inventory not found");

            if (req.Quantity > wip.Quantity) throw new InvalidOperationException("Insufficient inventory quantity");

            // Reduce inventory and update rack
            wip.Quantity -= req.Quantity;
            wip.LastUpdated = DateTime.UtcNow;
            _wipRepo.Update(wip);
            await _wipRepo.SaveChangesAsync();

            var rack = await _rackRepo.GetByIdAsync(wip.RackId);
            if (rack != null)
            {
                rack.Occupied -= req.Quantity;
                if (rack.Occupied < 0) rack.Occupied = 0;
                _rackRepo.Update(rack);
                await _rackRepo.SaveChangesAsync();
            }

            req.Status = CheckoutRequestStatus.Approved;
            req.ApprovedBy = approvedBy;
            req.ApprovedDate = DateTime.UtcNow;
            _checkoutRepo.Update(req);
            await _checkoutRepo.SaveChangesAsync();

            // Notify employee
            var employee = await _employeeRepo.GetByIdAsync(req.EmployeeId);
            var product = await _productRepo.GetByIdAsync(wip.ProductId);
            var rackInfo = await _rackRepo.GetByIdAsync(wip.RackId);

            var title = "Checkout Approved";
            var message = $"Your checkout request of {req.Quantity} for Product {product?.ProductCode} from Rack {rackInfo?.RackCode} has been approved.";

            await _notificationService.CreateNotificationAsync(new Models.Notification
            {
                Title = title,
                Message = message,
                RecipientEmployeeId = req.EmployeeId,
                RecipientRole = "Employee",
                Timestamp = DateTime.UtcNow
            });

            return new CheckoutRequestDto
            {
                CheckoutRequestId = req.CheckoutRequestId,
                InventoryId = req.InventoryId,
                EmployeeId = req.EmployeeId,
                Quantity = req.Quantity,
                Status = req.Status,
                RequestedDate = req.RequestedDate,
                ApprovedBy = req.ApprovedBy,
                ApprovedDate = req.ApprovedDate,
                Reason = req.Reason
            };
        }

        public async Task<CheckoutRequestDto> RejectRequestAsync(int requestId, int rejectedBy, string reason)
        {
            var req = await _checkoutRepo.GetByIdAsync(requestId);
            if (req == null) throw new InvalidOperationException("Request not found");
            if (req.Status != CheckoutRequestStatus.Pending) throw new InvalidOperationException("Request is not pending");

            req.Status = CheckoutRequestStatus.Rejected;
            req.ApprovedBy = rejectedBy;
            req.ApprovedDate = DateTime.UtcNow;
            req.Reason = reason;

            _checkoutRepo.Update(req);
            await _checkoutRepo.SaveChangesAsync();

            // Notify employee
            var wip = await _wipRepo.GetByIdAsync(req.InventoryId);
            var product = await _productRepo.GetByIdAsync(wip.ProductId);
            var rackInfo = await _rackRepo.GetByIdAsync(wip.RackId);

            var title = "Checkout Rejected";
            var message = $"Your checkout request of {req.Quantity} for Product {product?.ProductCode} from Rack {rackInfo?.RackCode} has been rejected. Reason: {reason}";

            await _notificationService.CreateNotificationAsync(new Models.Notification
            {
                Title = title,
                Message = message,
                RecipientEmployeeId = req.EmployeeId,
                RecipientRole = "Employee",
                Timestamp = DateTime.UtcNow
            });

            return new CheckoutRequestDto
            {
                CheckoutRequestId = req.CheckoutRequestId,
                InventoryId = req.InventoryId,
                EmployeeId = req.EmployeeId,
                Quantity = req.Quantity,
                Status = req.Status,
                RequestedDate = req.RequestedDate,
                ApprovedBy = req.ApprovedBy,
                ApprovedDate = req.ApprovedDate,
                Reason = req.Reason
            };
        }
    }
}
