using StockSense.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Interfaces.Repositories
{
    public interface IWarehouseRepository : IGenericRepository<Warehouse>
    {
        Task<Warehouse?> GetWithStockLevelsAsync(Guid id);
    }
}
