using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.Dashboard.Queries;
using StockSense.Application.Features.Dashboard.Queries.GetDashboardSummary;
using StockSense.Application.Features.Dashboard.Queries.GetMonthlyMovements;
using StockSense.Application.Features.Dashboard.Queries.GetTopMovingProducts;

namespace StockSense.WebAPI.Controllers;

[Authorize]
public class DashboardController : BaseController
{
    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        var result = await Sender.Send(new GetDashboardSummaryQuery());
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts([FromQuery] int top = 10)
    {
        var result = await Sender.Send(new GetTopMovingProductsQuery { Top = top });
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpGet("monthly-movements")]
    public async Task<IActionResult> GetMonthlyMovements([FromQuery] int year = 0)
    {
        var query = new GetMonthlyMovementsQuery
        {
            Year = year == 0 ? DateTime.UtcNow.Year : year
        };
        var result = await Sender.Send(query);
        return Ok(ApiResponse<object>.SuccessResult(result));
    }
}