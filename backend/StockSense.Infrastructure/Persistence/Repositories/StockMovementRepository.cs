using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Domain.Enums;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class StockMovementRepository : GenericRepository<StockMovement>, IStockMovementRepository
{
    public StockMovementRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<StockMovement>> GetByProductIdAsync(Guid productId)
        => await _dbSet
            .Include(sm => sm.Warehouse)
            .Where(sm => sm.ProductId == productId)
            .OrderByDescending(sm => sm.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<StockMovement>> GetByWarehouseIdAsync(Guid warehouseId)
        => await _dbSet
            .Include(sm => sm.Product)
            .Where(sm => sm.WarehouseId == warehouseId)
            .OrderByDescending(sm => sm.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<StockMovement>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        => await _dbSet
            .Include(sm => sm.Product)
            .Include(sm => sm.Warehouse)
            .Where(sm => sm.CreatedAt >= startDate && sm.CreatedAt <= endDate)
            .OrderByDescending(sm => sm.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<StockMovement>> GetByMovementTypeAsync(MovementType movementType)
        => await _dbSet
            .Include(sm => sm.Product)
            .Include(sm => sm.Warehouse)
            .Where(sm => sm.MovementType == movementType)
            .OrderByDescending(sm => sm.CreatedAt)
            .ToListAsync();
}