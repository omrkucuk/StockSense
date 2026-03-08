using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Commands.ApprovePurchaseRequest
{
    public record ApprovePurchaseRequestCommand : IRequest<bool>
    {
        public Guid Id { get; init; }

        public ApprovePurchaseRequestCommand(Guid id)
        {
            Id = id;
        }
    }
}
