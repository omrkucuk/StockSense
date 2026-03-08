using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.DTOs.PurchaseRequests
{
    public class PurchaseRequestItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSKU { get; set; }
        public int RequestedQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => RequestedQuantity * UnitPrice;
    }
}
