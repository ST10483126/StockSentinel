This guide covers the prerequisites, local database options, configuration, migration workflow, and commands needed to build and run the current StockSentinel scaffold.

# Development setup

## Prerequisites

- .NET 10 SDK.
- Git.
- A SQL Server instance for running either web host with the default migration setting.
- Docker for SQL Server on Linux or Codespaces, or SQL Server LocalDB on Windows.

From the repository root, restore the pinned local EF tool and project packages:

```bash
dotnet tool restore
dotnet restore StockSentinel.sln
```

## SQL Server on Linux or Codespaces

Set a local-only strong password in your shell; do not put it in source control:

```bash
export MSSQL_SA_PASSWORD='Replace-With-A-Strong-Local-Password!'
docker run --name stocksentinel-sql \
  -e ACCEPT_EULA=Y \
  -e MSSQL_SA_PASSWORD="$MSSQL_SA_PASSWORD" \
  -p 1433:1433 \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

Set both runtime user secrets:

```bash
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=StockSentinel;User Id=sa;Password=$MSSQL_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True;" --project src/StockSentinel.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost,1433;Database=StockSentinel;User Id=sa;Password=$MSSQL_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True;" --project src/StockSentinel.Web
```

The design-time factory uses a separate environment variable. Set it before using EF tools:

```bash
export STOCKSENTINEL_CONNECTION="Server=localhost,1433;Database=StockSentinel;User Id=sa;Password=$MSSQL_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True;"
```

## SQL Server LocalDB on Windows

Install SQL Server LocalDB, then set the connection string for both hosts:

```powershell
dotnet user-secrets set "ConnectionStrings:Default" "Server=(localdb)\MSSQLLocalDB;Database=StockSentinel;Trusted_Connection=True;TrustServerCertificate=True;" --project src/StockSentinel.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=(localdb)\MSSQLLocalDB;Database=StockSentinel;Trusted_Connection=True;TrustServerCertificate=True;" --project src/StockSentinel.Web
$env:STOCKSENTINEL_CONNECTION = "Server=(localdb)\MSSQLLocalDB;Database=StockSentinel;Trusted_Connection=True;TrustServerCertificate=True;"
```

The design-time factory falls back to a LocalDB placeholder if `STOCKSENTINEL_CONNECTION` is not set. The fallback is for EF tooling and is not a runtime application connection.

## Add and apply migrations

The local manifest pins `dotnet-ef` to an EF Core 10.0.x release. From the repository root:

```bash
dotnet ef migrations add MigrationName --project src/StockSentinel.Data --startup-project src/StockSentinel.Api
dotnet ef database update --project src/StockSentinel.Data --startup-project src/StockSentinel.Api
dotnet ef migrations has-pending-model-changes --project src/StockSentinel.Data --startup-project src/StockSentinel.Api
```

The design-time factory reads `STOCKSENTINEL_CONNECTION`; EF commands do not use the hosts' user-secret configuration through that factory. Ensure the variable points to the intended development database before applying a migration.

## Run the applications

Configure user secrets and make SQL Server reachable first. Both `appsettings.json` files set `Database:ApplyMigrationsOnStartup` to `true`; each host will apply pending migrations and stop with a Critical log if it cannot connect or migrate.

In separate terminals:

```bash
dotnet run --project src/StockSentinel.Api
```

```bash
dotnet run --project src/StockSentinel.Web
```

The API host currently has no inventory endpoints. The MVC host currently contains only the default template pages.

## Troubleshooting

- **Startup fails with the migration error:** check that SQL Server is running and `ConnectionStrings:Default` is set for the host being run.
- **EF tooling uses an unexpected database:** inspect `STOCKSENTINEL_CONNECTION`; the factory uses the LocalDB placeholder when the variable is missing.
- **`dotnet ef` is not found:** run `dotnet tool restore` from the repository root, where `dotnet-tools.json` is located.
- **API tests try to migrate:** the API test factory overrides `Database:ApplyMigrationsOnStartup` to `false`; use that factory for test hosts.
- **No API routes appear:** inventory controllers have not been implemented yet.
- **LocalDB does not work on Linux:** LocalDB is Windows-only; use SQL Server in Docker instead.

For general project conventions, see [Contributing](../CONTRIBUTING.md) and [Testing](testing.md).
