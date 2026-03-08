using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
{
    public CategoryRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Category>> GetRootCategoriesAsync()
        => await _dbSet
            .Where(c => c.ParentCategoryId == null)
            .ToListAsync();

    public async Task<IEnumerable<Category>> GetWithSubCategoriesAsync()
        => await _dbSet
            .Include(c => c.SubCategories)
            .Where(c => c.ParentCategoryId == null)
            .ToListAsync();

    public async Task<Category?> GetWithProductsAsync(Guid id)
        => await _dbSet
            .Include(c => c.Products)
            .Include(c => c.SubCategories)
            .FirstOrDefaultAsync(c => c.Id == id);
}