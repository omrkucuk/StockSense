using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.Warehouses.Commands;
using StockSense.Application.Features.Warehouses.Commands.CreateWarehouse;
using StockSense.Application.Features.Warehouses.Commands.UpdateWarehouse;
using StockSense.Application.Features.Warehouses.Queries;
using StockSense.Application.Features.Warehouses.Queries.GetWarehouses;

namespace StockSense.WebAPI.Controllers;

[Authorize]
public class WarehousesController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await Sender.Send(new GetWarehousesQuery());
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseCommand command)
    {
        var id = await Sender.Send(command);
        return Ok(ApiResponse<Guid>.SuccessResult(id, "Warehouse created successfully."));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWarehouseCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(ApiResponse<bool>.SuccessResult(result, "Warehouse updated successfully."));
    }
}