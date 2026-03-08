using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public string SKU { get; set; }
        public string Barcode { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int CriticalStockLevel { get; set; }
        public bool IsActive { get; set; } = true;

        public Guid CategoryId { get; set; }
        public Guid SupplierId { get; set; }

        // Navigation
        public Category Category { get; set; }
        public Supplier Supplier { get; set; }
        public ICollection<StockLevel> StockLevels { get; set; } = new List<StockLevel>();
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
        public ICollection<PurchaseRequestItem> PurchaseRequestItems { get; set; } = new List<PurchaseRequestItem>();
    }
}
