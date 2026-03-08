using MediatR;
using StockSense.Application.DTOs.Dashboard;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Dashboard.Queries.GetTopMovingProducts
{
    public class GetTopMovingProductsQueryHandler : IRequestHandler<GetTopMovingProductsQuery, List<TopMovingProductResult>>
    {
        private readonly IDashboardRepository _dashboardRepository;

        public GetTopMovingProductsQueryHandler(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<List<TopMovingProductResult>> Handle(GetTopMovingProductsQuery request, CancellationToken cancellationToken)
        {
            return await _dashboardRepository.GetTopMovingProductsAsync(request.Top);
        }
    }
}
