using StockSense.Domain.Entities;
using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Interfaces.Repositories
{
    public interface IStockMovementRepository : IGenericRepository<StockMovement>
    {
        Task<IEnumerable<StockMovement>> GetByProductIdAsync(Guid productId);
        Task<IEnumerable<StockMovement>> GetByWarehouseIdAsync(Guid warehouseId);
        Task<IEnumerable<StockMovement>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<StockMovement>> GetByMovementTypeAsync(MovementType movementType);
    }
}
