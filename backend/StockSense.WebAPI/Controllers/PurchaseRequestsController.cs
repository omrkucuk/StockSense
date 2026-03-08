using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockSense.Application.Common.Models;
using StockSense.Application.Features.PurchaseRequests.Commands;
using StockSense.Application.Features.PurchaseRequests.Commands.ApprovePurchaseRequest;
using StockSense.Application.Features.PurchaseRequests.Commands.CreatePurchaseRequest;
using StockSense.Application.Features.PurchaseRequests.Commands.RejectPurchaseRequest;
using StockSense.Application.Features.PurchaseRequests.Queries;
using StockSense.Application.Features.PurchaseRequests.Queries.GetPurchaseRequests;

namespace StockSense.WebAPI.Controllers;

[Authorize]
public class PurchaseRequestsController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetPurchaseRequestsQuery query)
    {
        var result = await Sender.Send(query);
        return Ok(ApiResponse<object>.SuccessResult(result));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,WarehouseManager")]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseRequestCommand command)
    {
        var id = await Sender.Send(command);
        return Ok(ApiResponse<Guid>.SuccessResult(id, "Purchase request created successfully."));
    }

    [HttpPut("{id:guid}/approve")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Approve(Guid id)
    {
        var result = await Sender.Send(new ApprovePurchaseRequestCommand(id));
        return Ok(ApiResponse<bool>.SuccessResult(result, "Purchase request approved."));
    }

    [HttpPut("{id:guid}/reject")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectPurchaseRequestCommand command)
    {
        var result = await Sender.Send(command with { Id = id });
        return Ok(ApiResponse<bool>.SuccessResult(result, "Purchase request rejected."));
    }
}