using MediatR;
using StockSense.Application.DTOs.Dashboard;
using StockSense.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Dashboard.Queries.GetTopMovingProducts
{
    public record GetTopMovingProductsQuery : IRequest<List<TopMovingProductResult>>
    {
        public int Top { get; set; } = 10;
    }
}
