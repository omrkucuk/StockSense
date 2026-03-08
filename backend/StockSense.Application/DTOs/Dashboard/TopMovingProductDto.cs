using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.DTOs.Dashboard
{
    public class TopMovingProductDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public int TotalMovements { get; set; }
        public int TotalQuantityIn { get; set; }
        public int TotalQuantityOut { get; set; }
    }
}
