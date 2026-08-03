using Microsoft.EntityFrameworkCore;
using wipmanagement.api.Data;
using wipmanagement.api.Models;

namespace wipmanagement.api.Services
{
    public class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;

        public DatabaseSeeder(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // ensure database created
            await _context.Database.EnsureCreatedAsync();

            // create admin employee if none
            var adminCode = "admin";
            if (!await _context.Employees.AnyAsync(e => e.EmployeeCode == adminCode))
            {
                var admin = new Employee
                {
                    EmployeeCode = adminCode,
                    Name = "Administrator",
                    Email = "admin@example.com",
                    Role = "Admin",
                    Department = "IT",
                    Shift = "A",
                    IsActive = true,
                    PasswordHash = HashPassword("Admin@123"),
                    CreatedAt = DateTime.UtcNow
                };
                _context.Employees.Add(admin);
                await _context.SaveChangesAsync();
            } 

            // seed some sample products (if none exist) with Category and Quantity
            if (!await _context.Products.AnyAsync())
            {
                var products = new[]
                {
                    new Product { ProductCode = "P-001", Name = "Motor", Description = "Motor assembly", Status = "Active", QRCode = "", Category = "Electrical", Quantity = 10 },
                    new Product { ProductCode = "P-002", Name = "Bolt", Description = "Steel bolt", Status = "Active", QRCode = "", Category = "Hardware", Quantity = 500 },
                    new Product { ProductCode = "P-003", Name = "Bearing", Description = "Ball bearing", Status = "Active", QRCode = "", Category = "Mechanical", Quantity = 150 }
                };
                _context.Products.AddRange(products);
                await _context.SaveChangesAsync();
            }

            // Ensure default racks exist. Create default warehouse if needed.
            var defaultRackCodes = new[]
            {
                "RACK-A1","RACK-A2","RACK-A3",
                "RACK-B1","RACK-B2","RACK-B3",
                "RACK-C1","RACK-C2","RACK-C3"
            };

            // If there are no racks at all, create defaults (but ensure no duplicates by RackCode)
            if (!await _context.Racks.AnyAsync())
            {
                // find a warehouse to attach racks to; create one if none exist
                var warehouse = await _context.Warehouses.FirstOrDefaultAsync();
                if (warehouse == null)
                {
                    warehouse = new Warehouse { Name = "Default Warehouse", Location = "Default Location" };
                    _context.Warehouses.Add(warehouse);
                    await _context.SaveChangesAsync();
                }

                foreach (var code in defaultRackCodes)
                {
                    // double-check by code to avoid duplicates
                    if (await _context.Racks.AnyAsync(r => r.RackCode == code)) continue;

                    var rack = new Rack { RackCode = code, WarehouseId = warehouse.WarehouseId, Capacity = 100, Occupied = 0 };
                    _context.Racks.Add(rack);
                }

                await _context.SaveChangesAsync();
            }
        }

        private static string HashPassword(string password)
        {
            using var sha = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
