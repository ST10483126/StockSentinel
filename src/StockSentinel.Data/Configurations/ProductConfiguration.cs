using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockSentinel.Core.Entities;

namespace StockSentinel.Data.Configurations;

/// <summary>Configures product columns and its category relationship.</summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <summary>Applies the product key, name column, and restrictive category foreign key.</summary>
    /// <param name="builder">The EF Core builder for the Product entity.</param>
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.HasOne(x => x.Category)
            .WithMany()
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
