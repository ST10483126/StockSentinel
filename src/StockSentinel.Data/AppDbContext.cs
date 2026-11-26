using Microsoft.EntityFrameworkCore;
using StockSentinel.Core.Entities;

namespace StockSentinel.Data;

/// <summary>EF Core context for inventory categories, suppliers, products, batches, and movements.</summary>
public class AppDbContext : DbContext
{
    /// <summary>Initializes the context with its configured database options.</summary>
    /// <param name="options">Provider and context options supplied by the host or design-time factory.</param>
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    /// <summary>Gets the category set.</summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>Gets the supplier set.</summary>
    public DbSet<Supplier> Suppliers => Set<Supplier>();

    /// <summary>Gets the product set.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>Gets the batch set.</summary>
    public DbSet<Batch> Batches => Set<Batch>();

    /// <summary>Gets the stock movement set.</summary>
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    /// <summary>Applies the entity configuration classes from this assembly.</summary>
    /// <param name="modelBuilder">The builder used to configure the EF Core model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
