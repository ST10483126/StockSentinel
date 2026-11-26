This document describes the implemented solution layers, project dependencies, and runtime composition so contributors can place future work in the appropriate project.

# Architecture

## Layers and dependency rule

`StockSentinel.Core` contains the domain entities, enums, and pure domain calculations. Core has no project or infrastructure dependencies. `StockSentinel.Data` references Core and provides `AppDbContext`, SQL Server configuration, entity mappings, the design-time factory, and EF Core migrations. The API and MVC projects are separate ASP.NET Core hosts; each references both Core and Data.

The dependency rule is inward: Core depends on nothing; Data depends on Core; each host depends on Core and Data. The API test project references the API host, while the Core test project references Core.

```mermaid
flowchart LR
    Api[StockSentinel.Api] --> Data[StockSentinel.Data]
    Api --> Core[StockSentinel.Core]
    Web[StockSentinel.Web] --> Data
    Web --> Core
    Data --> Core
```

## Runtime composition

Both hosts register `AddDbContextFactory<AppDbContext>` configured with `ConnectionStrings:Default` and register `TimeProvider.System` as a singleton. When `Database:ApplyMigrationsOnStartup` is true, each host creates a scope, obtains the context factory, creates a context, and calls `Migrate()`. A migration failure is logged at Critical level and rethrown, stopping startup.

```mermaid
flowchart TD
    Api[API host] --> DbFactory[AppDbContext factory]
    Web[MVC host] --> DbFactory
    DbFactory --> SqlServer[(SQL Server)]
    Api --> Core[Shared Core rules]
    Web --> Core
```

The design-time `AppDbContextFactory` is separate from runtime registration. EF tooling reads `STOCKSENTINEL_CONNECTION`; if absent, it uses the LocalDB placeholder in the factory. The application hosts instead read `ConnectionStrings:Default`.

Although both hosts register `TimeProvider.System`, the current static domain rules take `DateOnly today` as an argument and do not resolve or call `TimeProvider`. Future application services can obtain the current date through the injected provider and pass it to Core.

The `Services` and `Abstractions` folders are currently empty scaffolding. Application services, API endpoints, and inventory workflows are Planned.
