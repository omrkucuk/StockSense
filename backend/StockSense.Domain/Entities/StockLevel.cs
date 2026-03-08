using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Entities
{
    public class StockLevel : BaseEntity
    {
        public int CurrentQuantity { get; set; }
        public int ReservedQuantity { get; set; }
        public int AvailableQuantity => CurrentQuantity - ReservedQuantity;

        public Guid ProductId { get; set; }
        public Guid WarehouseId { get; set; }

        // Navigation
        public Product Product { get; set; }
        public Warehouse Warehouse { get; set; }
    }
}
