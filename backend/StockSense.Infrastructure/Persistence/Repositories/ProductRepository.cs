using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context) { }

    public async Task<Product?> GetByBarcodeAsync(string barcode)
        => await _dbSet.FirstOrDefaultAsync(p => p.Barcode == barcode);

    public async Task<Product?> GetBySkuAsync(string sku)
        => await _dbSet.FirstOrDefaultAsync(p => p.SKU == sku);

    public async Task<IEnumerable<Product>> GetLowStockProductsAsync()
        => await _dbSet
            .Include(p => p.StockLevels)
            .Where(p => p.StockLevels.Sum(sl => sl.CurrentQuantity) <= p.CriticalStockLevel)
            .ToListAsync();

    public async Task<Product?> GetWithDetailsAsync(Guid id)
        => await _dbSet
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.StockLevels)
                .ThenInclude(sl => sl.Warehouse)
            .FirstOrDefaultAsync(p => p.Id == id);
}