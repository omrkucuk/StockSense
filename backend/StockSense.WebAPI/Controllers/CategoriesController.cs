using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.Categories.Commands;
using StockSense.Application.Features.Categories.Commands.CreateCategory;
using StockSense.Application.Features.Categories.Commands.DeleteCategory;
using StockSense.Application.Features.Categories.Commands.UpdateCategory;
using StockSense.Application.Features.Categories.Queries;
using StockSense.Application.Features.Categories.Queries.GetCategories;
using StockSense.Application.Features.Categories.Queries.GetCategoryById;

namespace StockSense.WebAPI.Controllers;

//[Authorize]
public class CategoriesController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool onlyRoots = false)
    {
        var result = await Sender.Send(new GetCategoriesQuery { OnlyRoots = onlyRoots });
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await Sender.Send(new GetCategoryByIdQuery(id));
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpPost]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
    {
        var id = await Sender.Send(command);
        return CreatedAtAction(nameof(GetById), new { id },
            ApiResponse<Guid>.SuccessResult(id, "Category created successfully."));
    }

    [HttpPut("{id:guid}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(ApiResponse<bool>.SuccessResult(result, "Category updated successfully."));
    }

    [HttpDelete("{id:guid}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await Sender.Send(new DeleteCategoryCommand(id));
        return Ok(ApiResponse<bool>.SuccessResult(result, "Category deleted successfully."));
    }
}