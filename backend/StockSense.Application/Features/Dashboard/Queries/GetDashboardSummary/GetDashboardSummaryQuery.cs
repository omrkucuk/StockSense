using MediatR;
using StockSense.Application.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Dashboard.Queries.GetDashboardSummary
{
    public record GetDashboardSummaryQuery : IRequest<DashboardSummaryDto>
    {
    }
}
