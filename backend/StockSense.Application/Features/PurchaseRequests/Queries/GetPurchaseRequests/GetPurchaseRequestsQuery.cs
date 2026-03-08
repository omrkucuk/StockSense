using MediatR;
using StockSense.Application.Common.Models;
using StockSense.Application.DTOs.PurchaseRequests;
using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Queries.GetPurchaseRequests
{
    public record GetPurchaseRequestsQuery : IRequest<PagedResult<PurchaseRequestResponseDto>>
    {
        public Guid? SupplierId { get; init; }
        public PurchaseRequestStatus? Status { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }
}
