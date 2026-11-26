# Contributing

This guide explains how to propose changes to StockSentinel while keeping the solution structure, tests, and documentation consistent.

## Branches and commits

- Branch from the current `main` and use `type/short-description` names, such as `feat/batch-receiving`, `fix/expiry-boundary`, or `docs/development-guide`.
- Use concise imperative commit subjects with a conventional prefix: `feat:`, `fix:`, `docs:`, `test:`, `refactor:`, or `chore:`.
- Keep commits focused and do not include generated build output, secrets, or unrelated formatting.

## Where code belongs

- Put domain rules and entities in `src/StockSentinel.Core`. Keep rules pure and cover them with unit tests in `tests/StockSentinel.Core.Tests`.
- Put EF Core context and mappings in `src/StockSentinel.Data`.
- Keep API and MVC controllers thin. They should validate transport input and coordinate application behavior rather than duplicate domain rules.
- Put API integration tests in `tests/StockSentinel.Api.Tests`. Use its `ApiWebApplicationFactory`, which disables automatic migrations for tests.
- API endpoints, application services, and inventory MVC screens are Planned; do not describe them as implemented until they exist.

## Run the solution

From the repository root:

```bash
dotnet tool restore
dotnet restore StockSentinel.sln
dotnet build StockSentinel.sln
dotnet test StockSentinel.sln
```

Running either host requires a reachable SQL Server and a `ConnectionStrings:Default` user secret. See [development setup](docs/development.md).

## Pull request checklist

- [ ] The change is focused and follows the project structure.
- [ ] `dotnet build StockSentinel.sln` succeeds.
- [ ] `dotnet test StockSentinel.sln` passes.
- [ ] Relevant documentation and examples are updated.
- [ ] No secrets, generated `bin/` or `obj/` files, or unrelated changes are included.
- [ ] Schema changes include the appropriate EF configuration and migration, with migration contents reviewed.
