using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Domain;

/// <summary>Provides the expiry, on-hand unit count, and decimal unit cost used to value one batch.</summary>
/// <param name="ExpiryDate">The optional calendar expiry date.</param>
/// <param name="OnHand">The calculated number of units currently in the batch.</param>
/// <param name="UnitCost">The acquisition cost per unit, expressed as a decimal.</param>
public sealed record BatchStock(DateOnly? ExpiryDate, int OnHand, decimal UnitCost);

/// <summary>Provides the type, signed quantity, unit cost, and UTC timestamp of a movement.</summary>
/// <param name="Type">The movement type to include or exclude from the written-off total.</param>
/// <param name="QuantityChange">The signed number of units; write-offs are expected to be negative.</param>
/// <param name="UnitCost">The acquisition cost per unit, expressed as a decimal.</param>
/// <param name="OccurredAtUtc">The movement timestamp, expressed in UTC by application convention.</param>
public sealed record MovementValueLine(
    MovementType Type,
    int QuantityChange,
    decimal UnitCost,
    DateTime OccurredAtUtc);

/// <summary>Contains the two expiry-related loss totals, before any presentation rounding.</summary>
/// <param name="AtRisk">Decimal value of on-hand stock in the ExpiringSoon status.</param>
/// <param name="ExpiredInStock">Decimal value of on-hand stock in the Expired status.</param>
public sealed record LossSummary(decimal AtRisk, decimal ExpiredInStock);

/// <summary>Calculates batch expiry losses and written-off movement values.</summary>
public static class LossCalculator
{
    /// <summary>Calculates at-risk and expired-in-stock values using decimal arithmetic without rounding.</summary>
    /// <param name="batches">Batches with their already-calculated on-hand units and unit costs.</param>
    /// <param name="today">The calendar date used for expiry classification.</param>
    /// <param name="alertWindowDays">The nonnegative expiry alert-window length in days.</param>
    /// <returns>The at-risk and expired-in-stock decimal totals.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The alert window is negative.</exception>
    public static LossSummary Calculate(
        IEnumerable<BatchStock> batches,
        DateOnly today,
        int alertWindowDays)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(alertWindowDays);

        decimal atRisk = 0;
        decimal expiredInStock = 0;

        foreach (var batch in batches)
        {
            switch (ExpiryPolicy.GetStatus(batch.ExpiryDate, today, alertWindowDays))
            {
                case ExpiryStatus.ExpiringSoon:
                    atRisk += batch.OnHand * batch.UnitCost;
                    break;
                case ExpiryStatus.Expired:
                    expiredInStock += batch.OnHand * batch.UnitCost;
                    break;
            }
        }

        return new LossSummary(atRisk, expiredInStock);
    }

    /// <summary>Totals the value of WriteOff movements in a half-open UTC time interval.</summary>
    /// <param name="movements">Movement lines to examine.</param>
    /// <param name="fromUtc">Inclusive start timestamp.</param>
    /// <param name="toUtc">Exclusive end timestamp.</param>
    /// <returns>The sum of absolute written-off units multiplied by decimal unit cost.</returns>
    public static decimal WrittenOff(
        IEnumerable<MovementValueLine> movements,
        DateTime fromUtc,
        DateTime toUtc)
    {
        decimal total = 0;

        foreach (var movement in movements)
        {
            if (movement.Type == MovementType.WriteOff
                && movement.OccurredAtUtc >= fromUtc
                && movement.OccurredAtUtc < toUtc)
            {
                total += Math.Abs((decimal)movement.QuantityChange) * movement.UnitCost;
            }
        }

        return total;
    }
}
