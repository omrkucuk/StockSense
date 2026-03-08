using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Commands.CreatePurchaseRequest
{
    public record CreatePurchaseRequestCommand : IRequest<Guid>
    {
        public Guid SupplierId { get; init; }
        public string? Note { get; init; }
        public List<CreatePurchaseRequestItemCommand> Items { get; init; } = new();
    }
}
