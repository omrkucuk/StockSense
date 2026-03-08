using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Warehouses.Commands.CreateWarehouse
{
    public record CreateWarehouseCommand : IRequest<Guid>
    {
        public string Name { get; init; }
        public string? Location { get; init; }
    }
}
