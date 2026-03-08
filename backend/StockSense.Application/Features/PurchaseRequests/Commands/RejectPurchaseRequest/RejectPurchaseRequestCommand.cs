using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Commands.RejectPurchaseRequest
{
    public record RejectPurchaseRequestCommand : IRequest<bool>
    {
        public Guid Id { get; init; }
        public string? RejectionNote { get; init; }
    }
}
