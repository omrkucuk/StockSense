using StockSense.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Interfaces.Repositories
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<Product?> GetByBarcodeAsync(string barcode);
        Task<Product?> GetBySkuAsync(string sku);
        Task<IEnumerable<Product>> GetLowStockProductsAsync();
        Task<Product?> GetWithDetailsAsync(Guid id);
    }
}
