using MediatR;
using StockSense.Application.DTOs.Dashboard;
using StockSense.Domain.Enums;
using StockSense.Domain.Interfaces;
using StockSense.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Dashboard.Queries.GetDashboardSummary
{
    public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IDashboardRepository _dashboardRepository;

        public GetDashboardSummaryQueryHandler(IUnitOfWork uow, IDashboardRepository dashboardRepository)
        {
            _uow = uow;
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
        {
            var totalStockValue = await _dashboardRepository.GetTotalStockValueAsync();
            var lowStockCount = await _dashboardRepository.GetLowStockCountAsync();

            return new DashboardSummaryDto
            {
                TotalProducts = _uow.Products.Query().Count(p => !p.IsDeleted && p.IsActive),
                TotalWarehouses = _uow.Warehouses.Query().Count(w => !w.IsDeleted && w.IsActive),
                TotalSuppliers = _uow.Suppliers.Query().Count(s => !s.IsDeleted && s.IsActive),
                LowStockCount = lowStockCount,
                PendingPurchaseRequests = _uow.PurchaseRequests.Query()
                    .Count(pr => pr.Status == PurchaseRequestStatus.Pending),
                TotalStockValue = totalStockValue
            };
        }
    }
}
