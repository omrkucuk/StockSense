using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StockSense.Domain.Entities;
using StockSense.Infrastructure.Persistence.Context;

namespace StockSense.WebAPI.Extensions;

public static class SeedDataExtensions
{
    public static async Task SeedAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            await context.Database.MigrateAsync();

            // Rolleri oluştur
            string[] roles = { "Admin", "WarehouseManager", "Viewer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(role));
                    logger.LogInformation("Role created: {Role}", role);
                }
            }

            // Admin kullanıcısı oluştur
            var adminEmail = "admin@stocksense.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new AppUser
                {
                    Id = Guid.NewGuid(),
                    FirstName = "Admin",
                    LastName = "User",
                    Email = adminEmail,
                    UserName = adminEmail,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                    logger.LogInformation("Admin user created.");
                }
            }

            // Test için warehouse ve category seed
            if (!await context.Warehouses.AnyAsync())
            {
                context.Warehouses.Add(new Domain.Entities.Warehouse
                {
                    Id = Guid.NewGuid(),
                    Name = "Main Warehouse",
                    Location = "Istanbul",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });

                await context.SaveChangesAsync();
                logger.LogInformation("Seed data created.");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Seed data error: {Message}", ex.Message);
        }
    }
}