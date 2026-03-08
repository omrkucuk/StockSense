using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Entities
{
    public class PurchaseRequestItem : BaseEntity
    {
        public int RequestedQuantity { get; set; }
        public decimal UnitPrice { get; set; }

        public Guid PurchaseRequestId { get; set; }
        public Guid ProductId { get; set; }

        // Navigation
        public PurchaseRequest PurchaseRequest { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}
