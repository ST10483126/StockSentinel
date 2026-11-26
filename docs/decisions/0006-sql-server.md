This decision records the current relational database provider and notes the alternative that remains open for release review.

# ADR 0006: SQL Server

## Context

StockSentinel requires relational constraints, indexes, and EF Core migrations. The current schema and provider are configured for SQL Server.

## Decision

Use SQL Server with Entity Framework Core's SQL Server provider for the current implementation.

## Consequences

Local development uses SQL Server in Docker on Linux or Codespaces and LocalDB on Windows. The schema contains SQL Server-specific types and check-constraint expressions. SQLite was considered and remains open for review before release; no SQLite provider or compatibility layer is implemented.

## Status

Accepted
