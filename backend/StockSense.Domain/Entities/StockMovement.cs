using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Entities
{
    public class StockMovement : BaseEntity
    {
        public MovementType MovementType { get; set; }
        public int Quantity { get; set; }
        public Decimal UnitPrice { get; set; }
        public Decimal TotalPrice => Quantity * UnitPrice;
        public string ReferenceNo { get; set; }
        public string Note { get; set; }
        public string CreatedBy { get; set; }

        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }

        // Navigation
        public Product Product { get; set; } = null!;
        public Warehouse Warehouse { get; set; } = null!;
    }
}
