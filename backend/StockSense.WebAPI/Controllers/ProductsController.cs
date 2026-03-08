using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.Products.Commands.CreateProduct;
using StockSense.Application.Features.Products.Commands.DeleteProduct;
using StockSense.Application.Features.Products.Commands.UpdateProduct;
using StockSense.Application.Features.Products.Queries.GetProductById;
using StockSense.Application.Features.Products.Queries.GetProducts;

namespace StockSense.WebAPI.Controllers;

//[Authorize]
public class ProductsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetProductsQuery query)
    {
        var result = await Sender.Send(query);
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Sender.Send(new GetProductByIdQuery(id));
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpPost]
    //[Authorize(Roles = "Admin,WarehouseManager")]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var id = await Sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id },
            ApiResponse<Guid>.SuccessResult(id, "Product created successfully."));
    }

    [HttpPut("{id:guid}")]
    //[Authorize(Roles = "Admin,WarehouseManager")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(ApiResponse<bool>.SuccessResult(result, "Product updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await Sender.Send(new DeleteProductCommand(id));
        return Ok(ApiResponse<bool>.SuccessResult(result, "Product deleted successfully."));
    }
}