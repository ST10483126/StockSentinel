using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockSentinel.Core.Entities;

namespace StockSentinel.Data.Configurations;

/// <summary>Configures movement constraints, indexes, and the batch relationship.</summary>
public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    /// <summary>Applies the primary key, nonzero quantity check, batch index, and restrictive foreign key.</summary>
    /// <param name="builder">The EF Core builder for the StockMovement entity.</param>
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.Batch)
            .WithMany()
            .HasForeignKey(x => x.BatchId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.ToTable(x => x.HasCheckConstraint("CK_StockMovement_QuantityChange_NotZero", "[QuantityChange] <> 0"));
        builder.HasIndex(x => x.BatchId);
    }
}
