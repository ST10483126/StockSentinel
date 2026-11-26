This guide documents the current unit and host-startup tests, how to run them, and the intended manual verification approach as the API and UI are implemented.

# Testing

## Strategy

- **Unit tests (implemented):** test pure Core rules without a database or system clock.
- **Integration smoke test (implemented):** starts the API with `WebApplicationFactory` while explicitly disabling startup migrations, then verifies the host responds.
- **Manual verification (Planned):** once inventory workflows are implemented, verify receiving batches, movement history, expiry classification, loss totals, archiving conflicts, and CSV downloads against a development SQL Server.

## Run tests

From the repository root:

```bash
dotnet test StockSentinel.sln
```

CI runs restore, Release build, and Release tests on Ubuntu with the .NET 10 SDK. See [the workflow](../.github/workflows/ci.yml).

## Current coverage

The Core test project currently has 36 xUnit cases covering:

- Expiry boundaries: today, yesterday, inclusive alert-window end, days beyond the window, no expiry, zero/negative windows, month end, year end, and leap day.
- On-hand arithmetic, movement sign rules, zero changes, adjustment notes, and prevention of negative stock.
- Loss totals, exact decimal arithmetic, exclusive/inclusive UTC interval bounds, WriteOff filtering, and large quantities.

The API test project currently has one host-startup smoke test. It does not connect to SQL Server or apply migrations. There are no endpoint, MVC UI, database integration, or manual test scripts yet.

## Test conventions

- Use xUnit and plain `Assert`; do not add FluentAssertions without an explicit decision.
- Name test classes `<Subject>Tests` and methods `<Method>_<ExpectedBehavior>`.
- Use fixed `DateOnly` and UTC `DateTime` values. Do not use `DateTime.Now` in rule tests.
- Keep Core rule tests independent from EF Core, SQL Server, and host configuration.
- Keep API integration tests on the test `WebApplicationFactory`, which sets `Database:ApplyMigrationsOnStartup` to `false`.

Manual test scenarios and endpoint coverage will be expanded when those features are implemented.
