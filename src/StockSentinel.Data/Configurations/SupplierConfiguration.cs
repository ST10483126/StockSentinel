using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockSentinel.Core.Entities;

namespace StockSentinel.Data.Configurations;

/// <summary>Configures supplier columns and the unique name index.</summary>
public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    /// <summary>Applies the primary key, required name, and unique name index.</summary>
    /// <param name="builder">The EF Core builder for the Supplier entity.</param>
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.Name).IsUnique();
    }
}
