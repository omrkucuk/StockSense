using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Commands.CreatePurchaseRequest
{
    public record CreatePurchaseRequestItemCommand
    {
        public Guid ProductId { get; init; }
        public int RequestedQuantity { get; init; }
        public decimal UnitPrice { get; init; }
    }
}
