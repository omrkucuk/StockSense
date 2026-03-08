using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StockSense.Domain.Interfaces;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Infrastructure.Services
{
    public class HangfireJobService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEmailService _emailService;
        private readonly IDashboardRepository _dashboardRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<HangfireJobService> _logger;

        public HangfireJobService(IUnitOfWork uow, IEmailService emailService, IDashboardRepository dashboardRepository, IConfiguration configuration, ILogger<HangfireJobService> logger)
        {
            _uow = uow;
            _emailService = emailService;
            _dashboardRepository = dashboardRepository;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendLowStockAlertAsync()
        {
            _logger.LogInformation("Running low stock alert job...");

            var lowStockProducts = await _uow.Products.GetLowStockProductsAsync();

            if (!lowStockProducts.Any())
            {
                _logger.LogInformation("No low stock products found");
                return;
            }

            var adminEmail = _configuration["Email:AdminEmail"]!;
            var productNames = lowStockProducts.Select(p => $"{p.Name} (SKU: {p.SKU})");

            await _emailService.SendLowStockAlertAsync(adminEmail, productNames);

            _logger.LogInformation("Low stock alert sent for {Count} products", lowStockProducts.Count());
        }

        public async Task SendDailyStockSummaryAsync()
        {
            _logger.LogInformation("Running daily stock summary job...");

            var totalValue = await _dashboardRepository.GetTotalStockValueAsync();
            var lowStockCount = await _dashboardRepository.GetLowStockCountAsync();
            var topProducts = await _dashboardRepository.GetTopMovingProductsAsync(5);

            var topProductRows = string.Join("", topProducts.Select(p => $@"
            <tr>
                <td>{p.ProductName}</td>
                <td>{p.SKU}</td>
                <td>{p.TotalQuantityIn}</td>
                <td>{p.TotalQuantityOut}</td>
            </tr>"));

            var htmlBody = $@"
            <h2>Daily Stock Summary — {DateTime.Now:dd/MM/yyyy}</h2>
            <table border='1' cellpadding='8'>
                <tr><td><strong>Total Stock Value</strong></td><td>${totalValue:N2}</td></tr>
                <tr><td><strong>Low Stock Products</strong></td><td>{lowStockCount}</td></tr>
            </table>
            <br/>
            <h3>Top 5 Moving Products</h3>
            <table border='1' cellpadding='8'>
                <tr>
                    <th>Product</th>
                    <th>SKU</th>
                    <th>Stock In</th>
                    <th>Stock Out</th>
                </tr>
                {topProductRows}
            </table>";

            var adminEmail = _configuration["Email:AdminEmail"]!;
            await _emailService.SendDailyStockSummaryAsync(adminEmail, htmlBody);

            _logger.LogInformation("Daily stock summary sent successfully.");
        }
    }
}
