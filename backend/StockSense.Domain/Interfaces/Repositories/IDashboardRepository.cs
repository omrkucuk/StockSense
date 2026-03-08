using StockSense.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Interfaces.Repositories
{
    public interface IDashboardRepository
    {
        Task<decimal> GetTotalStockValueAsync();
        Task<int> GetLowStockCountAsync();
        Task<List<TopMovingProductResult>> GetTopMovingProductsAsync(int top);
        Task<List<MonthlyMovementResult>> GetMonthlyMovementsAsync(int year);
    }
}
