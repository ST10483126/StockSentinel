This decision records the target retention behavior for categories, suppliers, and products so historical batches and movements remain interpretable.

# ADR 0003: Archive instead of delete

## Context

Historical batches and movements refer to products, categories, and suppliers. Deleting those records could break history or conflict with restrictive foreign keys.

## Decision

Archive categories, suppliers, and products rather than deleting them. A product with stock on hand must be written off before it can be archived.

## Consequences

The three entity types have an `IsArchived` field and the schema restricts deletion through foreign keys. Archive operations and the stock-on-hand archive rule are Planned; there are no archive services or endpoints yet.

## Status

Accepted
