using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using StockSense.Application.DTOs.Dashboard;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Domain.Models;

namespace StockSense.Infrastructure.Persistence.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly string _connectionString;

    public DashboardRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    private SqlConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<decimal> GetTotalStockValueAsync()
    {
        const string sql = @"
            SELECT ISNULL(SUM(sl.CurrentQuantity * p.UnitPrice), 0)
            FROM StockLevels sl
            INNER JOIN Products p ON p.Id = sl.ProductId
            WHERE p.IsDeleted = 0";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<decimal>(sql);
    }

    public async Task<int> GetLowStockCountAsync()
    {
        const string sql = @"
            SELECT COUNT(DISTINCT p.Id)
            FROM Products p
            LEFT JOIN StockLevels sl ON sl.ProductId = p.Id
            WHERE p.IsDeleted = 0
            GROUP BY p.Id, p.CriticalStockLevel
            HAVING ISNULL(SUM(sl.CurrentQuantity), 0) <= p.CriticalStockLevel";

        using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<List<TopMovingProductResult>> GetTopMovingProductsAsync(int top)
    {
        var sql = @$"
            SELECT TOP (@Top)
                p.Id AS ProductId,
                p.Name AS ProductName,
                p.SKU,
                COUNT(sm.Id) AS TotalMovements,
                ISNULL(SUM(CASE WHEN sm.MovementType = 1 THEN sm.Quantity ELSE 0 END), 0) AS TotalQuantityIn,
                ISNULL(SUM(CASE WHEN sm.MovementType = 2 THEN sm.Quantity ELSE 0 END), 0) AS TotalQuantityOut
            FROM Products p
            LEFT JOIN StockMovements sm ON sm.ProductId = p.Id
            WHERE p.IsDeleted = 0
            GROUP BY p.Id, p.Name, p.SKU
            ORDER BY TotalMovements DESC";

        using var connection = CreateConnection();
        var result = await connection.QueryAsync<TopMovingProductResult>(sql, new { Top = top });
        return result.ToList();
    }

    public async Task<List<MonthlyMovementResult>> GetMonthlyMovementsAsync(int year)
    {
        const string sql = @"
            SELECT
                YEAR(sm.CreatedAt) AS Year,
                MONTH(sm.CreatedAt) AS Month,
                ISNULL(SUM(CASE WHEN sm.MovementType = 1 THEN sm.Quantity ELSE 0 END), 0) AS TotalIn,
                ISNULL(SUM(CASE WHEN sm.MovementType = 2 THEN sm.Quantity ELSE 0 END), 0) AS TotalOut
            FROM StockMovements sm
            WHERE YEAR(sm.CreatedAt) = @Year
            GROUP BY YEAR(sm.CreatedAt), MONTH(sm.CreatedAt)
            ORDER BY Month";

        using var connection = CreateConnection();
        var result = await connection.QueryAsync<MonthlyMovementResult>(sql, new { Year = year });
        return result.ToList();
    }
}