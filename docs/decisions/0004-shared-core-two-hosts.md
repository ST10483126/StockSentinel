This decision records the separation between reusable inventory rules and the two planned application hosts.

# ADR 0004: Shared Core with two hosts

## Context

The system needs both an MVC site and a REST API while keeping business rules consistent between them.

## Decision

Use separate ASP.NET Core API and MVC hosts that reference shared Core and Data projects. Core has no project dependencies; Data depends on Core.

## Consequences

Both hosts use the same domain entities, calculators, EF context, and SQL Server mappings. Controllers and screens can be implemented independently without duplicating core rules. The inventory controllers and screens are Planned.

## Status

Accepted
