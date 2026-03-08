using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockSense.Domain.Entities;

namespace StockSense.Infrastructure.Persistence.Configurations;

public class StockLevelConfiguration : IEntityTypeConfiguration<StockLevel>
{
    public void Configure(EntityTypeBuilder<StockLevel> builder)
    {
        builder.HasKey(sl => sl.Id);

        builder.HasIndex(sl => new { sl.ProductId, sl.WarehouseId })
            .IsUnique();

        builder.Ignore(sl => sl.AvailableQuantity);

        builder.HasOne(sl => sl.Product)
            .WithMany(p => p.StockLevels)
            .HasForeignKey(sl => sl.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sl => sl.Warehouse)
            .WithMany(w => w.StockLevels)
            .HasForeignKey(sl => sl.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}