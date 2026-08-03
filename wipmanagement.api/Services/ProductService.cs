using wipmanagement.api.DTOs;
using wipmanagement.api.Interfaces.Repositories;
using wipmanagement.api.Interfaces.Services;
using wipmanagement.api.Models;

namespace wipmanagement.api.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IWipInventoryRepository _wipInventoryRepository;
        private readonly IRackRepository _rackRepository;
        private readonly Data.ApplicationDbContext _context;

        public ProductService(IProductRepository productRepository, IWipInventoryRepository wipInventoryRepository, IRackRepository rackRepository, Data.ApplicationDbContext context)
        {
            _productRepository = productRepository;
            _wipInventoryRepository = wipInventoryRepository;
            _rackRepository = rackRepository;
            _context = context;
        }

        public async Task<ProductDto> CreateAsync(ProductCreateDto dto)
        {
            if (await _productRepository.ExistsByCodeAsync(dto.ProductCode))
                throw new InvalidOperationException("Product code already exists");

            // Start transaction to create product and initial inventory atomically
            using var tx = await _context.Database.BeginTransactionAsync();

            var product = new Product
            {
                ProductCode = dto.ProductCode,
                Name = dto.Name,
                Description = dto.Description,
                Status = dto.Status,
                QRCode = dto.QRCode,
                Category = dto.Category,
                Quantity = dto.Quantity
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            // After creating product, create initial WIP inventory if none exists
            var existingInventories = await _wipInventoryRepository.GetAllActiveAsync();
            var hasInventory = existingInventories.Any(w => w.ProductId == product.ProductId);
            if (!hasInventory)
            {
                // find a rack with available capacity
                var racks = await _rackRepository.GetAllActiveAsync();
                // choose a rack that has enough remaining capacity for the new product quantity
                var availableRack = racks.FirstOrDefault(r => (r.Capacity - r.Occupied) >= dto.Quantity);
                if (availableRack == null)
                {
                    // rollback and surface friendly message
                    await tx.RollbackAsync();
                    throw new InvalidOperationException("No Rack Capacity Available");
                }

                var wip = new Models.WipInventory
                {
                    ProductId = product.ProductId,
                    RackId = availableRack.RackId,
                    Quantity = dto.Quantity,
                    LastUpdated = DateTime.UtcNow
                };
                await _wipInventoryRepository.AddAsync(wip);

                // update rack occupancy (safe to add because we checked capacity above)
                availableRack.Occupied += dto.Quantity;
                _rackRepository.Update(availableRack);

                await _wipInventoryRepository.SaveChangesAsync();
                await _rackRepository.SaveChangesAsync();
            }

            await tx.CommitAsync();

            return new ProductDto
            {
                ProductId = product.ProductId,
                ProductCode = product.ProductCode,
                Name = product.Name,
                Description = product.Description,
                Status = product.Status,
                QRCode= product.QRCode,
                Category = product.Category,
                Quantity = product.Quantity
            };
        }

        public async Task<IEnumerable<ProductDto>> GetAllAsync()
        {
            var all = await _productRepository.GetAllActiveAsync();
            return all.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                ProductCode = p.ProductCode,
                Name = p.Name,
                Description = p.Description,
                Status = p.Status,
                QRCode = p.QRCode
                ,Category = p.Category,
                Quantity = p.Quantity
            });
        }

        public async Task<ProductDto?> GetByIdAsync(int id)
        {
            var p = await _productRepository.GetByIdAsync(id);
            if (p == null) return null;
            return new ProductDto
            {
                ProductId = p.ProductId,
                ProductCode = p.ProductCode,
                Name = p.Name,
                Description = p.Description
                ,Category = p.Category,
                Quantity = p.Quantity
            };
        }

        public async Task<ProductDto> UpdateAsync(ProductUpdateDto dto)
        {
            var p = await _productRepository.GetByIdAsync(dto.ProductId);
            if (p == null) throw new InvalidOperationException("Product not found");

            // check duplicate code
            if (p.ProductCode != dto.ProductCode && await _productRepository.ExistsByCodeAsync(dto.ProductCode))
                throw new InvalidOperationException("Product code already exists");

            p.ProductCode = dto.ProductCode;
            p.Name = dto.Name;
            p.Description = dto.Description;
            p.Category = dto.Category;
            p.Quantity = dto.Quantity;
            p.Status = dto.Status ?? p.Status;
            p.QRCode = dto.QRCode ?? p.QRCode;

            _productRepository.Update(p);
            await _productRepository.SaveChangesAsync();

            return new ProductDto
            {
                ProductId = p.ProductId,
                ProductCode = p.ProductCode,
                Name = p.Name,
                Description = p.Description,
                Status = p.Status,
                QRCode = p.QRCode,
                Category = p.Category,
                Quantity = p.Quantity
            };
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            var p = await _productRepository.GetByIdAsync(id);
            if (p == null) return false;

            // Soft-delete product
            p.IsDeleted = true;
            _productRepository.Update(p);

            // Find all active WIP inventories related to this product
            var inventories = (await _wipInventoryRepository.GetAllActiveAsync())
                .Where(w => w.ProductId == p.ProductId)
                .ToList();

            foreach (var w in inventories)
            {
                // Decrease rack occupancy and ensure it does not go below zero
                var rack = await _rackRepository.GetByIdAsync(w.RackId);
                if (rack != null)
                {
                    rack.Occupied -= w.Quantity;
                    if (rack.Occupied < 0) rack.Occupied = 0;
                    _rackRepository.Update(rack);
                }

                // Soft-delete the inventory
                w.IsDeleted = true;
                _wipInventoryRepository.Update(w);
            }

            // Persist changes for product, inventories and racks
            await _productRepository.SaveChangesAsync();
            await _wipInventoryRepository.SaveChangesAsync();
            await _rackRepository.SaveChangesAsync();

            return true;
        }
    }
}
