using StockSense.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Interfaces.Repositories
{
    public interface IStockLevelRepository : IGenericRepository<StockLevel>
    {
        Task<StockLevel?> GetByProductAndWarehouseAsync(Guid productId, Guid warehouseId);
        Task<IEnumerable<StockLevel>> GetByProductIdAsync(Guid productId);
        Task<IEnumerable<StockLevel>> GetByWarehouseIdAsync(Guid warehouseId);
    }
}
