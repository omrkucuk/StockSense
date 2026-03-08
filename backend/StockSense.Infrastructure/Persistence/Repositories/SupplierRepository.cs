using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class SupplierRepository : GenericRepository<Supplier>, ISupplierRepository
{
    public SupplierRepository(AppDbContext context) : base(context) { }

    public async Task<Supplier?> GetWithProductsAsync(Guid id)
        => await _dbSet
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);
}