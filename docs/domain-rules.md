This document explains the implemented pure domain calculations, their terminology, and target business rules with worked examples; it distinguishes current Core behavior from workflows that are still Planned.

# Domain rules

## Glossary

- **Batch:** one delivery of a product, with its own received quantity, cost, dates, and optional supplier.
- **Quantity change:** a signed integer movement against one batch. Negative values reduce stock; positive values increase it.
- **On hand:** the batch's received quantity plus all movement changes.
- **Today:** a `DateOnly` input supplied by the caller. Core does not read a system clock.
- **Alert window:** the nonnegative number of days used to identify batches that will expire soon.
- **Unit cost:** the decimal cost per unit, expressed in South African Rand by the v1.0 target.

## Expiry

`ExpiryPolicy.GetStatus(expiryDate, today, alertWindowDays)` implements the current expiry classification:

- A null expiry date gives `NoExpiry`.
- An expiry date before today gives `Expired`.
- Today through today plus the alert window, inclusive, gives `ExpiringSoon`.
- A later date gives `Ok`.
- A negative alert window throws `ArgumentOutOfRangeException`.

For example, with today `2026-06-15` and a 30-day window, `2026-06-14` is `Expired`; `2026-06-15` through `2026-07-15` are `ExpiringSoon`; `2026-07-16` is `Ok`; and a null date is `NoExpiry`. The expiry date itself is not expired, so it remains sellable under the target rule.

## Stock movements and on-hand quantity

`StockCalculator.OnHand(quantityReceived, movementChanges)` adds all signed changes to the received quantity. A negative result throws `DomainRuleException`; a result above `Int32.MaxValue` also throws `DomainRuleException` because the method returns `int`.

`StockCalculator.ValidateMovement(type, quantityChange, currentOnHand, note)` currently rejects zero changes; positive Sale, WriteOff, and Return changes; unsupported enum values; adjustments with null, empty, or whitespace-only notes; and any change that would take on hand below zero. Adjustment changes may be positive or negative when a nonblank note is supplied.

Example: a batch received as 10 units with a Sale movement of `-3` has `10 + (-3) = 7` units on hand. Selling `-10` from 10 leaves zero; selling `-11` is rejected. An Adjustment of `-2` followed by `+1` changes a starting quantity of 3 to 2, a net change of `-1`.

The database check constraint also rejects a zero movement quantity, but movement sign and nonnegative on-hand checks are implemented by Core, not by the migration. Rules for correcting a batch's received quantity and checking its existing movements are Planned.

## Loss calculations

`LossCalculator.Calculate` returns a `LossSummary` with separate `AtRisk` and `ExpiredInStock` totals. It uses `ExpiryPolicy` to assign each batch to at most one total, multiplying on-hand units by decimal unit cost without rounding inside the calculation. `NoExpiry` and `Ok` batches contribute to neither total.

`LossCalculator.WrittenOff` sums `abs(QuantityChange) × UnitCost` only for `WriteOff` lines in the half-open UTC interval `fromUtc <= OccurredAtUtc < toUtc`.

Worked example for today `2026-06-15` and a 30-day window:

| Batch | Expiry | On hand | Unit cost | Result |
| --- | --- | ---: | ---: | --- |
| A | `2026-06-25` | 7 | R12.50 | At risk: `7 × 12.50 = R87.50` |
| B | `2026-06-14` | 4 | R2.50 | Expired in stock: `4 × 2.50 = R10.00` |
| C | No expiry | 5 | R10.00 | No loss total |

For written-off value, a `WriteOff` of `-2` units at R3.50 each within the selected interval contributes `abs(-2) × 3.50 = R7.00`. A Sale movement is excluded. A movement exactly at `fromUtc` is included; one exactly at `toUtc` is excluded.

All three calculators are implemented as static Core code and do not access a database, EF Core, or the clock. Dashboard aggregation and user workflows that consume these calculations are Planned.
