This decision records the date and timestamp types used for expiry dates and stock movement events.

# ADR 0005: Batch dates and movement timestamps

## Context

Expiry and receipt dates represent calendar days, whereas movements are events that need an ordered timestamp.

## Decision

Use `DateOnly` for `Batch.ReceivedDate` and nullable `Batch.ExpiryDate`. Use `DateTime` for `StockMovement.OccurredAtUtc`, with UTC as the application convention.

## Consequences

Batch dates are stored as SQL `date`; movement timestamps are stored as `datetime2`. The current model does not enforce `DateTimeKind.Utc`; callers must follow the convention until a dedicated enforcement policy is implemented.

## Status

Accepted
