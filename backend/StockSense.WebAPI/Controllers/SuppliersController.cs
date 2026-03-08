using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.Suppliers.Commands;
using StockSense.Application.Features.Suppliers.Commands.CreateSuppliers;
using StockSense.Application.Features.Suppliers.Commands.DeleteSuppliers;
using StockSense.Application.Features.Suppliers.Commands.UpdateSuppliers;
using StockSense.Application.Features.Suppliers.Queries;
using StockSense.Application.Features.Suppliers.Queries.GetSupplierById;
using StockSense.Application.Features.Suppliers.Queries.GetSuppliers;

namespace StockSense.WebAPI.Controllers;

//[Authorize]
public class SuppliersController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetSuppliersQuery query)
    {
        var result = await Sender.Send(query);
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Sender.Send(new GetSupplierByIdQuery(id));
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpPost]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateSupplierCommand command)
    {
        var id = await Sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id },
            ApiResponse<Guid>.SuccessResult(id, "Supplier created successfully."));
    }

    [HttpPut("{id:guid}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSupplierCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(ApiResponse<bool>.SuccessResult(result, "Supplier updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await Sender.Send(new DeleteSupplierCommand(id));
        return Ok(ApiResponse<bool>.SuccessResult(result, "Supplier deleted successfully."));
    }
}