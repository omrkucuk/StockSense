using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Warehouses.Commands.UpdateWarehouse
{
    public record UpdateWarehouseCommand : IRequest<bool>
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Location { get; init; }
        public bool IsActive { get; init; }

    }
}
