using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Xunit;
using wipmanagement.api.Data;
using wipmanagement.api.Models;
using wipmanagement.api.Repositories;
using wipmanagement.api.Services;

namespace wipmanagement.api.tests.Tests
{
    public class InventoryApprovalTests
    {
        private ApplicationDbContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async System.Threading.Tasks.Task CheckOutCreatesPendingAndNotification()
        {
            using var context = CreateContext("db1");

            // Seed data
            var warehouse = new Warehouse { WarehouseId = 1, Name = "W1" };
            var rack = new Rack { RackId = 1, RackCode = "R1", Warehouse = warehouse, WarehouseId = warehouse.WarehouseId, Capacity = 100, Occupied = 0 };
            var product = new Product { ProductId = 1, Name = "Prod1", ProductCode = "P1", Quantity = 100 };
            var employee = new Employee { EmployeeId = 1, EmployeeCode = "E1", Name = "Alice", Email = "a@x.com" };
            var wip = new WipInventory { WipInventoryId = 1, Product = product, ProductId = product.ProductId, Rack = rack, RackId = rack.RackId, Quantity = 100 };

            context.Warehouses.Add(warehouse);
            context.Racks.Add(rack);
            context.Products.Add(product);
            context.Employees.Add(employee);
            context.WipInventories.Add(wip);
            await context.SaveChangesAsync();

            var notifRepo = new NotificationRepository(context);
            var notifService = new NotificationService(notifRepo);
            var inventoryService = new InventoryService(context, notifService);

            var res = await inventoryService.CheckOutAsync(wip.WipInventoryId, 5, employee.EmployeeId);

            // Check checkout created
            var checkout = context.CheckOuts.FirstOrDefault();
            Assert.NotNull(checkout);
            Assert.Equal("Pending", checkout.Status);
            Assert.Equal(5, checkout.Quantity);

            // Check notification created
            var notifs = context.Notifications.ToList();
            Assert.NotEmpty(notifs);
            Assert.Contains(notifs, n => n.Title.Contains("Check-Out Request Pending") || n.Message.Contains("Status: Pending"));
        }

        [Fact]
        public async System.Threading.Tasks.Task ApproveCheckOutReducesInventoryAndNotifies()
        {
            using var context = CreateContext("db2");

            var warehouse = new Warehouse { WarehouseId = 1, Name = "W1" };
            var rack = new Rack { RackId = 1, RackCode = "R1", Warehouse = warehouse, WarehouseId = warehouse.WarehouseId, Capacity = 100, Occupied = 0 };
            var product = new Product { ProductId = 1, Name = "Prod1", ProductCode = "P1", Quantity = 100 };
            var employee = new Employee { EmployeeId = 1, EmployeeCode = "E1", Name = "Alice", Email = "a@x.com" };
            var admin = new Employee { EmployeeId = 2, EmployeeCode = "A1", Name = "Admin", Email = "admin@x.com" };
            var wip = new WipInventory { WipInventoryId = 1, Product = product, ProductId = product.ProductId, Rack = rack, RackId = rack.RackId, Quantity = 100 };

            context.Warehouses.Add(warehouse);
            context.Racks.Add(rack);
            context.Products.Add(product);
            context.Employees.Add(employee);
            context.Employees.Add(admin);
            context.WipInventories.Add(wip);
            await context.SaveChangesAsync();

            var notifRepo = new NotificationRepository(context);
            var notifService = new NotificationService(notifRepo);
            var inventoryService = new InventoryService(context, notifService);

            await inventoryService.CheckOutAsync(wip.WipInventoryId, 10, employee.EmployeeId);
            var checkout = context.CheckOuts.First();

            var ok = await inventoryService.ApproveCheckOutAsync(checkout.CheckOutId, admin.EmployeeId);
            Assert.True(ok);

            var updatedWip = await context.WipInventories.FindAsync(wip.WipInventoryId);
            Assert.Equal(90, updatedWip.Quantity);

            var updatedCheckout = await context.CheckOuts.FindAsync(checkout.CheckOutId);
            Assert.Equal("Approved", updatedCheckout.Status);

            var notifs = context.Notifications.Where(n => n.EmployeeId == employee.EmployeeId).ToList();
            Assert.NotEmpty(notifs);
            Assert.Contains(notifs, n => n.Title.Contains("Approved"));
        }
    }
}
