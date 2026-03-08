using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Domain.Enums;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class PurchaseRequestRepository : GenericRepository<PurchaseRequest>, IPurchaseRequestRepository
{
    public PurchaseRequestRepository(AppDbContext context) : base(context) { }

    public async Task<PurchaseRequest?> GetWithItemsAsync(Guid id)
        => await _dbSet
            .Include(pr => pr.Supplier)
            .Include(pr => pr.PurchaseRequestItems)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(pr => pr.Id == id);

    public async Task<IEnumerable<PurchaseRequest>> GetByStatusAsync(PurchaseRequestStatus status)
        => await _dbSet
            .Include(pr => pr.Supplier)
            .Include(pr => pr.PurchaseRequestItems)
            .Where(pr => pr.Status == status)
            .OrderByDescending(pr => pr.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<PurchaseRequest>> GetBySupplierIdAsync(Guid supplierId)
        => await _dbSet
            .Include(pr => pr.PurchaseRequestItems)
                .ThenInclude(i => i.Product)
            .Where(pr => pr.SupplierId == supplierId)
            .OrderByDescending(pr => pr.CreatedAt)
            .ToListAsync();
}