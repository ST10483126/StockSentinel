This decision records the boundary between deterministic domain calculations and host-level time or persistence services.

# ADR 0007: Pure domain rules

## Context

Expiry classification and stock/loss calculations need deterministic unit tests and should not require database access or a system clock.

## Decision

Keep the Core rules as pure static calculations. Pass `DateOnly today` to date-dependent methods; let an application host or service obtain the current date through a `TimeProvider`-style abstraction.

## Consequences

The current Core rules accept dates and values as method inputs and do not read a clock or database. Both hosts register `TimeProvider.System`, but no current service consumes it; connecting the provider to future workflows is Planned.

## Status

Accepted
