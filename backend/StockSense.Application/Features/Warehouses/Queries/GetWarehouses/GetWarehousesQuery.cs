using MediatR;
using StockSense.Application.DTOs.Warehouses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Warehouses.Queries.GetWarehouses
{
    public record GetWarehousesQuery : IRequest<List<WarehouseResponseDto>>
    {
    }
}
