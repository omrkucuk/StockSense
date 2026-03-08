using Hangfire;
using Serilog;
using StockSense.Application;
using StockSense.Infrastructure;
using StockSense.Infrastructure.Services;
using StockSense.WebAPI.Extensions;
using StockSense.WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Host.UseSerilog();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSwagger();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseHangfireDashboard("/hangfire");

// Hangfire recurring jobs
RecurringJob.AddOrUpdate<HangfireJobService>(
    "low-stock-alerts",
    job => job.SendLowStockAlertAsync(),
    Cron.Hourly);

RecurringJob.AddOrUpdate<HangfireJobService>(
    "daily-stock-summary",
    job => job.SendDailyStockSummaryAsync(),
    Cron.Daily(8));

app.SeedAsync();
app.MapControllers();

app.Run();
