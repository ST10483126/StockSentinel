This decision records why stock on hand is derived from the received quantity and movement history instead of persisted as a mutable quantity field.

# ADR 0002: Calculate stock on hand

## Context

Overwriting a quantity loses its audit trail and can cause the stored quantity to diverge from sales, write-offs, returns, or adjustments.

## Decision

Calculate batch on hand as `QuantityReceived + sum(QuantityChange)` for the batch. Do not store a quantity-on-hand column.

## Consequences

`StockCalculator.OnHand` implements the calculation and rejects a negative result. Future persistence queries and write workflows must preserve movement history and prevent concurrent changes from creating negative stock.

## Status

Accepted
