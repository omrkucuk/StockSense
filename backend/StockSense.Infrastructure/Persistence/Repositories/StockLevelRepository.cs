using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class StockLevelRepository : GenericRepository<StockLevel>, IStockLevelRepository
{
    public StockLevelRepository(AppDbContext context) : base(context) { }

    public async Task<StockLevel?> GetByProductAndWarehouseAsync(Guid productId, Guid warehouseId)
        => await _dbSet.FirstOrDefaultAsync(sl =>
            sl.ProductId == productId && sl.WarehouseId == warehouseId);

    public async Task<IEnumerable<StockLevel>> GetByProductIdAsync(Guid productId)
        => await _dbSet
            .Include(sl => sl.Warehouse)
            .Where(sl => sl.ProductId == productId)
            .ToListAsync();

    public async Task<IEnumerable<StockLevel>> GetByWarehouseIdAsync(Guid warehouseId)
        => await _dbSet
            .Include(sl => sl.Product)
            .Where(sl => sl.WarehouseId == warehouseId)
            .ToListAsync();
}