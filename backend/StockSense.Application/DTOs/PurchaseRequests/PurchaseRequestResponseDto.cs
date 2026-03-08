using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.DTOs.PurchaseRequests
{
    public class PurchaseRequestResponseDto
    {
        public Guid Id { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string RequestedBy { get; set; } = string.Empty;
        public PurchaseRequestStatus Status { get; set; }
        public string StatusName => Status.ToString();
        public string? Note { get; set; }
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public List<PurchaseRequestItemDto> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
        public DateTime CreatedAt { get; set; }
    }
}
