using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Entities
{
    public class Warehouse : BaseEntity
    {
        public string Name { get; set; }
        public string Location { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<StockLevel> StockLevels { get; set; } = new List<StockLevel>();
        public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
    }
}
