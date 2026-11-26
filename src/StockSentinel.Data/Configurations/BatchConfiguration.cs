using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockSentinel.Core.Entities;

namespace StockSentinel.Data.Configurations;

/// <summary>Configures batch columns, constraints, indexes, and relationships.</summary>
public class BatchConfiguration : IEntityTypeConfiguration<Batch>
{
    /// <summary>Applies SQL Server precision, checks, indexes, and restrictive foreign keys for batches.</summary>
    /// <param name="builder">The EF Core builder for the Batch entity.</param>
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
