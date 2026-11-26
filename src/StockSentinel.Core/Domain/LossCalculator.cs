using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Domain;

public sealed record BatchStock(DateOnly? ExpiryDate, int OnHand, decimal UnitCost);

public sealed record MovementValueLine(
    MovementType Type,
    int QuantityChange,
    decimal UnitCost,
    DateTime OccurredAtUtc);

public sealed record LossSummary(decimal AtRisk, decimal ExpiredInStock);

public static class LossCalculator
{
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
