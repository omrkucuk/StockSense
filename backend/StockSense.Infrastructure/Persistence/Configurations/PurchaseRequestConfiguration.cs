using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockSense.Domain.Entities;

namespace StockSense.Infrastructure.Persistence.Configurations;

public class PurchaseRequestConfiguration : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.HasKey(pr => pr.Id);

        builder.Property(pr => pr.RequestedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(pr => pr.Note)
            .HasMaxLength(500);

        builder.Property(pr => pr.ApprovedBy)
            .HasMaxLength(100);

        builder.HasOne(pr => pr.Supplier)
            .WithMany(s => s.PurchaseRequests)
            .HasForeignKey(pr => pr.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(pr => pr.PurchaseRequestItems)
            .WithOne(i => i.PurchaseRequest)
            .HasForeignKey(i => i.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(pr => !pr.IsDeleted);
    }
}