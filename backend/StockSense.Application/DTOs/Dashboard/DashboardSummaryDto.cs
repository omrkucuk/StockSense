using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalProducts { get; set; }
        public int TotalWarehouses { get; set; }
        public int TotalSuppliers { get; set; }
        public int LowStockCount { get; set; }
        public int PendingPurchaseRequests { get; set; }
        public decimal TotalStockValue { get; set; }
    }
}
