using MediatR;
using StockSense.Application.Common.Models;
using StockSense.Application.DTOs.StockMovements;
using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.StockMovements.Queries.GetStockMovements
{
    public record GetStockMovementsQuery : IRequest<PagedResult<StockMovementResponseDto>>
    {
        public Guid? ProductId { get; init; }
        public Guid? WarehouseId { get; init; }
        public MovementType? MovementType { get; init; }
        public DateTime? StartDate { get; init; }
        public DateTime? EndDate { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }
}
