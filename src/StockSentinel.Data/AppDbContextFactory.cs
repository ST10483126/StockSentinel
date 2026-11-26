using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StockSentinel.Data;

/// <summary>Creates an SQL Server context for EF design-time commands.</summary>
public sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    /// <summary>Creates a context using STOCKSENTINEL_CONNECTION or the LocalDB placeholder.</summary>
    /// <param name="args">Arguments supplied by the EF design-time tooling.</param>
    /// <returns>A context configured for the selected SQL Server connection.</returns>
    public AppDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("STOCKSENTINEL_CONNECTION")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=StockSentinel;Trusted_Connection=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AppDbContext(options);
    }
}
