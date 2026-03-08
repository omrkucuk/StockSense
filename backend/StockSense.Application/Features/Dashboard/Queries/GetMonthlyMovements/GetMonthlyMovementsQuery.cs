using MediatR;
using StockSense.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Dashboard.Queries.GetMonthlyMovements
{
    public record GetMonthlyMovementsQuery : IRequest<List<MonthlyMovementResult>>
    {
        public int Year { get; set; } = DateTime.UtcNow.Year;
    }
}
