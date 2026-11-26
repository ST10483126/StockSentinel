# StockSentinel

Batch-level inventory and expiry tracking for small shops.

[![CI](https://github.com/ST10483126/StockSentinel/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ST10483126/StockSentinel/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)

## Overview

StockSentinel is a .NET 10 solution for a retail inventory and expiry-tracking system. The target product combines an ASP.NET Core MVC site and a controller-based REST API backed by SQL Server and Entity Framework Core. Stock is modeled by delivery batch; the core project contains pure expiry, stock, and loss calculations. Tests use xUnit, and GitHub Actions provides CI.

## Project status

| Area | Status | Current state |
| --- | --- | --- |
| Solution scaffold, entities, EF configuration, and CI | Implemented | .NET 10 projects build and CI restores, builds, and tests the solution. |
| Initial database migration and startup migration support | Implemented | `InitialCreate` exists; both hosts apply migrations when `Database:ApplyMigrationsOnStartup` is enabled. |
| Core expiry, stock, and loss rules | Implemented | Pure calculations in Core with fixed-date unit tests. |
| Services and business workflows | Planned | No application services or inventory workflows yet. |
| REST API endpoints | Planned | No API controllers or inventory endpoints yet. |
| MVC inventory screens, dashboard, reports, and CSV export | Planned | Only the default MVC template pages exist. |
| Login and roles | Planned | Not implemented. |

## Features (v1.0 target)

The following describes the target, not current application behavior:

- **Stock:** products and categories; receive and correct batches with optional suppliers, batch numbers, dates, quantities, and unit costs; archive products, suppliers, and categories instead of deleting them.
- **Stock movements:** record Sale, WriteOff, Return, and Adjustment movements; preserve batch history; suggest earliest-expiry batches when selling; prevent negative stock.
- **Expiry and loss:** classify batches as Expired, ExpiringSoon, Ok, or NoExpiry; calculate at-risk, expired-in-stock, and written-off values in Rand; support confirmed bulk write-off and a dashboard summary.
- **Reports and usability:** search, filter, sort, and export stock, expiry, and loss reports to CSV.
- **Access (later phase):** Owner and Staff roles with different permissions.

Out of scope: point-of-sale integration, multiple shops, cloud sync, forecasting, supplier ordering, multi-currency, and VAT handling.

## Architecture

```mermaid
flowchart LR
    Api[StockSentinel.Api] --> Data[StockSentinel.Data]
    Api --> Core[StockSentinel.Core]
    Web[StockSentinel.Web] --> Data
    Web --> Core
    Data --> Core
```

The API and MVC hosts share Core and Data. See [Architecture](docs/architecture.md) for runtime and layer details.

## Domain model

```mermaid
erDiagram
    Category ||--o{ Product : categorizes
    Product ||--o{ Batch : stocked_as
    Supplier o|--o{ Batch : supplies
    Batch ||--o{ StockMovement : records
```

The persistent entities are Category, Supplier, Product, Batch, and StockMovement. See the [complete model and constraints](docs/data-model.md).

| Entity | Fields |
| --- | --- |
| Category | `Id`, `Name`, `IsArchived` |
| Supplier | `Id`, `Name`, `Phone`, `IsArchived` |
| Product | `Id`, `Name`, `CategoryId`, `IsArchived` |
| Batch | `Id`, `ProductId`, `SupplierId`, `BatchNumber`, `QuantityReceived`, `UnitCost`, `ReceivedDate`, `ExpiryDate` |
| StockMovement | `Id`, `BatchId`, `MovementType`, `QuantityChange`, `OccurredAtUtc`, `Note` |

Batch dates use `DateOnly`; movement timestamps use `DateTime` by UTC convention. Movement types are Sale, WriteOff, Return, and Adjustment. Expiry statuses are Expired, ExpiringSoon, Ok, and NoExpiry.

## Business rules

Core currently implements expiry classification, nonnegative on-hand calculations, movement validation, and loss calculations. Batch corrections, archive rules, FEFO suggestions, and application workflows remain planned. See [Business and domain rules](docs/domain-rules.md) for implemented behavior and worked examples.

## REST API (planned)

The planned REST surface includes products, categories, suppliers, batches, batch movements, dashboard summaries, expiry and loss reports, and CSV exports. No inventory API endpoints are implemented yet. See the [planned API contract](docs/api.md).

## Getting started

Prerequisites and platform-specific SQL Server instructions are in [Development setup](docs/development.md). In brief:

```bash
dotnet tool restore
dotnet restore StockSentinel.sln
dotnet build StockSentinel.sln
dotnet test StockSentinel.sln
```

Configure database connection secrets before running either host. Both applications apply migrations at startup by default.

## Configuration

Both hosts read `ConnectionStrings:Default` and `Expiry:AlertWindowDays` (default `30`). `Database:ApplyMigrationsOnStartup` is `true` in both `appsettings.json` files. Set a connection string with user secrets; do not commit credentials. The design-time migration factory reads `STOCKSENTINEL_CONNECTION`, falling back to a LocalDB placeholder. See [Configuration and development](docs/development.md).

## Testing

The Core test project covers expiry, stock, and loss calculations. The API test project contains a host-startup smoke test with migrations disabled. Run `dotnet test StockSentinel.sln`; see [Testing](docs/testing.md) for details.

## Documentation

- [Documentation index](docs/README.md)
- [Architecture](docs/architecture.md)
- [Domain rules](docs/domain-rules.md)
- [Data model](docs/data-model.md)
- [Planned API](docs/api.md)
- [Development setup](docs/development.md)
- [Testing](docs/testing.md)
- [Contributing](CONTRIBUTING.md)
- [Security policy](SECURITY.md)
- [Changelog](CHANGELOG.md)

## Roadmap

- [x] Solution scaffold, entities, EF configuration, and CI
- [x] Core rules and unit tests
- [x] Initial migration and migration-on-startup support
- [ ] Services and inventory workflows
- [ ] Products, batches, movements, categories, suppliers, and archiving in API and MVC
- [ ] Expiry and loss statuses, dashboard, and bulk write-off
- [ ] Search, filter, sort, and CSV export
- [ ] Login and roles, error logging, backup, and deployment

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md) for project conventions and pull request checks.

## Security

See [SECURITY.md](SECURITY.md) for private vulnerability reporting and dependency-audit policy.

## License

No project license has been chosen yet. Do not assume that the repository grants permission to use, modify, or redistribute its contents.
