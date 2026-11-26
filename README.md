# StockSentinel

StockSentinel is a .NET 10 retail inventory and expiry-tracking system.
It provides an MVC web application and a controller-based ASP.NET Core API
for tracking products, suppliers, stock batches, movements, and expiry risk.

## Technology

- .NET 10 / ASP.NET Core
- MVC web application and controller-based API
- Entity Framework Core 10 with SQL Server
- xUnit test projects
- GitHub Actions CI

## Solution Structure

```text
StockSentinel.sln
src/
  StockSentinel.Core/
    Entities/
    Domain/
    Services/
    Abstractions/
  StockSentinel.Data/
    Configurations/
  StockSentinel.Api/
    Controllers/
    Dtos/
    Validators/
  StockSentinel.Web/
    Controllers/
    Views/
    ViewModels/
tests/
  StockSentinel.Core.Tests/
  StockSentinel.Api.Tests/
```

## Domain Model

| Entity | Fields |
| --- | --- |
| Category | `Id`, `Name`, `IsArchived` |
| Supplier | `Id`, `Name`, `Phone`, `IsArchived` |
| Product | `Id`, `Name`, `CategoryId`, `IsArchived` |
| Batch | `Id`, `ProductId`, `SupplierId`, `BatchNumber`, `QuantityReceived`, `UnitCost`, `ReceivedDate`, `ExpiryDate` |
| StockMovement | `Id`, `BatchId`, `MovementType`, `QuantityChange`, `OccurredAtUtc`, `Note` |

`UnitCost` is a decimal value. Batch dates use `DateOnly`, while
`StockMovement.OccurredAtUtc` is a UTC `DateTime`.

Enums:

- `MovementType`: `Sale`, `WriteOff`, `Return`, `Adjustment`
- `ExpiryStatus`: `Expired`, `ExpiringSoon`, `Ok`, `NoExpiry`

## Configuration

Both applications read `ConnectionStrings:Default` and support the
`Expiry:AlertWindowDays` setting (`30` by default). Configure the SQL Server
connection with user secrets:

```bash
dotnet user-secrets set "ConnectionStrings:Default" "<SQL_SERVER_CONNECTION_STRING>" \
  --project src/StockSentinel.Api
dotnet user-secrets set "ConnectionStrings:Default" "<SQL_SERVER_CONNECTION_STRING>" \
  --project src/StockSentinel.Web
```

No database migrations are created or applied in this scaffold.

## Build and Test

```bash
dotnet restore StockSentinel.sln
dotnet build StockSentinel.sln
dotnet test StockSentinel.sln
```
