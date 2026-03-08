using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.StockMovements.Commands;
using StockSense.Application.Features.StockMovements.Commands.CreateStockMovement;
using StockSense.Application.Features.StockMovements.Queries;
using StockSense.Application.Features.StockMovements.Queries.GetStockMovements;

namespace StockSense.WebAPI.Controllers;

[Authorize]
public class StockMovementsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetStockMovementsQuery query)
    {
        var result = await Sender.Send(query);
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,WarehouseManager")]
    public async Task<IActionResult> Create([FromBody] CreateStockMovementCommand command)
    {
        var id = await Sender.Send(command);
        return Ok(ApiResponse<Guid>.SuccessResult(id, "Stock movement created successfully."));
    }
}