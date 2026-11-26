# StockSentinel

StockSentinel is a .NET 10 retail inventory and expiry-tracking system.
It provides an MVC web application and a controller-based ASP.NET Core API
for tracking products, suppliers, stock batches, movements, and expiry risk.

> Status: early development. The solution scaffold exists. Features, rules and API below are the v1.0 target, not current behaviour.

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
    AppDbContext.cs
    Migrations/
  StockSentinel.Api/
    Controllers/
    Dtos/
    Validators/
  StockSentinel.Web/
    Controllers/
    Views/
    ViewModels/
    wwwroot/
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

## Features (v1.0 target)

**Stock**
- Products with categories and suppliers
- Receive stock as batches: optional supplier, batch number, received date, optional expiry date, quantity, unit cost
- Correct batches; received quantity cannot drop below what has already left the batch
- Archive products, suppliers and categories instead of deleting them

**Stock movements**
- Record Sale, WriteOff, Return and Adjustment against a batch
- Full history per batch; quantities are never overwritten
- Earliest-expiry batch suggested first when selling, with override
- Stock on hand never goes below zero

**Expiry and loss**
- Status per batch: Expired, ExpiringSoon, Ok, NoExpiry
- Three loss figures in Rands: At risk, Expired in stock, Written off
- Bulk write-off of expired batches, with confirmation
- Dashboard summary of counts and Rand totals

**Reports and usability**
- Search, filter and sort
- CSV export: stock list, expiry report, loss summary

**Access (later phase)**
- Login with two roles: Owner (everything) and Staff (receive stock, record movements, view)

## Business rules

- On hand per batch = QuantityReceived + sum of QuantityChange. It is calculated, never stored, and never negative.
- Sale, WriteOff and Return movements have a negative QuantityChange. Adjustment may be positive or negative and requires a Note.
- Expired: ExpiryDate is before today. A batch is still sellable on its expiry date.
- ExpiringSoon: ExpiryDate is from today up to today + Expiry:AlertWindowDays (default 30), inclusive.
- NoExpiry: ExpiryDate is empty. Never flagged.
- Statuses are mutually exclusive, so nothing is counted twice.
- Loss uses unit cost, not selling price:
  - At risk = on hand x UnitCost for ExpiringSoon batches
  - Expired in stock = on hand x UnitCost for Expired batches
  - Written off = value of WriteOff movements in a date range
- Delete means archive. A product with stock on hand cannot be archived until the stock is written off.
- Money is decimal(18,2) in South African Rand; VAT is ignored. Batch dates are calendar dates with no time zone. Movement timestamps are UTC.
- "Today" comes from TimeProvider so tests can fix the date.

## REST API (planned)

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET, POST | /api/products | List (search, category, paging) or create |
| GET, PUT, DELETE | /api/products/{id} | Read, update, or archive (409 if stock on hand) |
| GET, POST | /api/categories, /api/suppliers | List or create |
| PUT, DELETE | /api/categories/{id}, /api/suppliers/{id} | Update or archive |
| GET, POST | /api/batches | List (filter by productId, status, days) or receive stock |
| GET, PUT | /api/batches/{id} | Read or correct a batch |
| GET, POST | /api/batches/{id}/movements | History, or record a movement |
| GET | /api/dashboard | Summary counts and Rand totals |
| GET | /api/reports/expiry | Expiry report |
| GET | /api/reports/loss | At risk, expired in stock, written off |
| GET | /api/exports/stock, /expiry, /loss | CSV downloads |

Conventions: plural nouns; 201 Created with a Location header on create; 400 validation, 404 missing, 409 rule conflict; errors use Problem Details; list endpoints are paged; controllers return DTOs, never entities.

## Roadmap

- [x] Scaffold: solution, projects, entities, EF configuration, CI
- [x] Core rules: ExpiryPolicy, StockCalculator, LossCalculator with unit tests
- [x] First migration, migrations applied at start-up with a clear error if the database is unreachable
- [ ] Inventory: products, receive stock, movements, categories, suppliers, archive (API and MVC screens)
- [ ] Expiry and loss: statuses, loss figures, dashboard, bulk write-off
- [ ] Search, filter, sort, CSV export
- [ ] Login and roles, error logging, backup, deployment

## Out of scope

Point-of-sale integration, multiple shops, cloud sync, forecasting, supplier ordering, multi-currency, VAT handling.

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

`Database:ApplyMigrationsOnStartup` controls whether each application applies
pending EF Core migrations during startup. It is `true` in both applications'
`appsettings.json` files. Set it to `false` in environments that should not
apply migrations automatically, such as API tests.

The initial EF Core migration is included and is applied at startup when this
setting is enabled. If SQL Server is unreachable or migrations cannot be
applied, the application logs a critical error and stops.

## Changelog

### Unreleased

- Added the .NET 10 solution scaffold with Core, Data, API, MVC, test projects, and CI.
- Added inventory entities and EF Core SQL Server configuration.
- Added pure expiry, stock, and loss domain rules with unit tests.
- Pinned `System.Security.Cryptography.Pkcs` to patched version `10.0.13`.
- Added the initial database migration and configurable migration-on-startup support.
- Documented the v1.0 target features, business rules, API, and roadmap.

## Build and Test

```bash
dotnet restore StockSentinel.sln
dotnet build StockSentinel.sln
dotnet test StockSentinel.sln
```
