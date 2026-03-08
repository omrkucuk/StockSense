using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Entities
{
    public class PurchaseRequest : BaseEntity
    {
        public string? RequestedBy { get; set; }
        public PurchaseRequestStatus Status { get; set; } = PurchaseRequestStatus.Pending;
        public string? Note { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public string? ApprovedBy { get; set; }

        public Guid SupplierId { get; set; }

        // Navigation
        public Supplier Supplier { get; set; }
        public ICollection<PurchaseRequestItem> PurchaseRequestItems { get; set; } = new List<PurchaseRequestItem>();
    }
}
