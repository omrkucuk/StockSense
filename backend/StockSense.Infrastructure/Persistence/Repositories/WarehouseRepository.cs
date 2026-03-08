using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class WarehouseRepository : GenericRepository<Warehouse>, IWarehouseRepository
{
    public WarehouseRepository(AppDbContext context) : base(context) { }

    public async Task<Warehouse?> GetWithStockLevelsAsync(Guid id)
        => await _dbSet
            .Include(w => w.StockLevels)
                .ThenInclude(sl => sl.Product)
            .FirstOrDefaultAsync(w => w.Id == id);
}