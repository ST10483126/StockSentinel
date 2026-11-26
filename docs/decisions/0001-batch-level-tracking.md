This decision records why inventory is modeled as deliveries with individual dates, costs, and suppliers rather than as one product-level quantity.

# ADR 0001: Batch-level tracking

## Context

Stock expiry and cost can differ between deliveries of the same product. A single product quantity cannot accurately identify which units are nearing expiry or what their acquisition cost was.

## Decision

Represent each receipt as a `Batch` linked to a `Product`, with its own received quantity, unit cost, dates, and optional supplier.

## Consequences

Expiry status and stock movements can be evaluated per delivery. Future receiving, correction, and sale workflows must preserve batch identity. Batch-level UI and workflows are Planned.

## Status

Accepted
