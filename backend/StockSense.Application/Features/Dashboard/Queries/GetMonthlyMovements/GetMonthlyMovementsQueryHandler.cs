using MediatR;
using StockSense.Application.DTOs.Dashboard;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Dashboard.Queries.GetMonthlyMovements
{
    public class GetMonthlyMovementsQueryHandler : IRequestHandler<GetMonthlyMovementsQuery, List<MonthlyMovementResult>>
    {
        private readonly IDashboardRepository _dashboardRepository;

        public GetMonthlyMovementsQueryHandler(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<List<MonthlyMovementResult>> Handle(GetMonthlyMovementsQuery request, CancellationToken cancellationToken)
        {
            return await _dashboardRepository.GetMonthlyMovementsAsync(request.Year);
        }
    }
}
