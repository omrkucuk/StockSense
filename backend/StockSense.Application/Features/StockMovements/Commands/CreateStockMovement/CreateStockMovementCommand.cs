using MediatR;
using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.StockMovements.Commands.CreateStockMovement
{
    public record CreateStockMovementCommand : IRequest<Guid>
    {
        public Guid ProductId { get; init; }
        public Guid WarehouseId { get; init; }
        public MovementType MovementType { get; init; }
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
        public string? ReferenceNo { get; init; }
        public string? Note { get; init; }
    }
}
