using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockSentinel.Core.Entities;

namespace StockSentinel.Data.Configurations;

public class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    public void Configure(EntityTypeBuilder<Batch> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BatchNumber).IsRequired().HasMaxLength(100);
        builder.Property(x => x.UnitCost).HasPrecision(18, 2);
        builder.HasOne(x => x.Product)
            .WithMany()
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Supplier)
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(x => x.HasCheckConstraint("CK_Batch_QuantityReceived_Positive", "[QuantityReceived] > 0"));
        builder.ToTable(x => x.HasCheckConstraint("CK_Batch_UnitCost_NonNegative", "[UnitCost] >= 0"));
        builder.HasIndex(x => x.ExpiryDate);
    }
}
