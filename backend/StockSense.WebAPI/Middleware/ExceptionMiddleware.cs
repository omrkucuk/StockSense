using System.Net;
using System.Text.Json;
using StockSense.Application.Common.Models;
using StockSense.Domain.Exceptions;
using FluentValidation;

namespace StockSense.WebAPI.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            NotFoundException ex => new
            {
                statusCode = ex.StatusCode,
                response = ApiResponse<object>.FailResult(ex.Message)
            },
            BusinessException ex => new
            {
                statusCode = ex.StatusCode,
                response = ApiResponse<object>.FailResult(ex.Message)
            },
            UnauthorizedException ex => new
            {
                statusCode = ex.StatusCode,
                response = ApiResponse<object>.FailResult(ex.Message)
            },
            ForbiddenException ex => new
            {
                statusCode = ex.StatusCode,
                response = ApiResponse<object>.FailResult(ex.Message)
            },
            ConflictException ex => new
            {
                statusCode = ex.StatusCode,
                response = ApiResponse<object>.FailResult(ex.Message)
            },
            ValidationException ex => new
            {
                statusCode = (int)HttpStatusCode.BadRequest,
                response = ApiResponse<object>.FailResult(
                    "Validation failed.",
                    ex.Errors.Select(e => e.ErrorMessage).ToList())
            },
            Exception ex => new
            {
                statusCode = (int)HttpStatusCode.InternalServerError,
                response = ApiResponse<object>.FailResult(ex.Message + " | " + ex.InnerException?.Message)
            }
        };

        context.Response.StatusCode = response.statusCode;

        var json = JsonSerializer.Serialize(response.response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}