using StockSentinel.Core.Domain;
using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Tests;

public class LossCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    [Fact]
    public void Calculate_ReturnsOnHandTimesUnitCostForAtRiskBatches()
    {
        var summary = LossCalculator.Calculate(
            [new BatchStock(Today.AddDays(5), 7, 12.50m)],
            Today,
            30);

        Assert.Equal(87.50m, summary.AtRisk);
        Assert.Equal(0m, summary.ExpiredInStock);
    }

    [Fact]
    public void Calculate_AddsValuesForMultipleBatches()
    {
        var summary = LossCalculator.Calculate(
            [
                new BatchStock(Today.AddDays(1), 2, 10m),
                new BatchStock(Today.AddDays(-1), 3, 5m)
            ],
            Today,
            30);

        Assert.Equal(20m, summary.AtRisk);
        Assert.Equal(15m, summary.ExpiredInStock);
    }

    [Fact]
    public void Calculate_ZeroOnHandHasZeroLoss()
    {
        var summary = LossCalculator.Calculate(
            [new BatchStock(Today.AddDays(-1), 0, 12.50m)],
            Today,
            30);

        Assert.Equal(0m, summary.ExpiredInStock);
    }

    [Fact]
    public void Calculate_PreservesExactDecimalTotals()
    {
        var batches = Enumerable.Range(0, 3)
            .Select(_ => new BatchStock(Today.AddDays(1), 1, 3.33m));

        var summary = LossCalculator.Calculate(batches, Today, 30);

        Assert.Equal(9.99m, summary.AtRisk);
    }

    [Fact]
    public void Calculate_ExpiredBatchesAreNotAlsoAtRisk()
    {
        var summary = LossCalculator.Calculate(
            [new BatchStock(Today.AddDays(-1), 4, 2.50m)],
            Today,
            30);

        Assert.Equal(0m, summary.AtRisk);
        Assert.Equal(10m, summary.ExpiredInStock);
    }

    [Fact]
    public void Calculate_IgnoresNoExpiryAndOkBatches()
    {
        var summary = LossCalculator.Calculate(
            [
                new BatchStock(null, 5, 10m),
                new BatchStock(Today.AddDays(31), 5, 10m)
            ],
            Today,
            30);

        Assert.Equal(0m, summary.AtRisk);
        Assert.Equal(0m, summary.ExpiredInStock);
    }

    [Fact]
    public void Calculate_LargeTotalsDoNotOverflowIntegerArithmetic()
    {
        var summary = LossCalculator.Calculate(
            [new BatchStock(Today.AddDays(1), 2_000_000_000, 2_000_000_000m)],
            Today,
            30);

        Assert.Equal(4_000_000_000_000_000_000m, summary.AtRisk);
    }

    [Fact]
    public void WrittenOff_CountsOnlyWriteOffMovements()
    {
        var movements = new[]
        {
            new MovementValueLine(MovementType.WriteOff, -2, 3.50m, Utc(2026, 6, 15)),
            new MovementValueLine(MovementType.Sale, -4, 3.50m, Utc(2026, 6, 15)),
            new MovementValueLine(MovementType.Return, -1, 3.50m, Utc(2026, 6, 15))
        };

        Assert.Equal(7m, LossCalculator.WrittenOff(movements, Utc(2026, 6, 15), Utc(2026, 6, 16)));
    }

    [Fact]
    public void WrittenOff_IncludesFromBoundAndExcludesToBound()
    {
        var movements = new[]
        {
            new MovementValueLine(MovementType.WriteOff, -1, 10m, Utc(2026, 6, 15)),
            new MovementValueLine(MovementType.WriteOff, -2, 10m, Utc(2026, 6, 16)),
            new MovementValueLine(MovementType.WriteOff, -3, 10m, Utc(2026, 6, 17))
        };

        Assert.Equal(30m, LossCalculator.WrittenOff(movements, Utc(2026, 6, 15), Utc(2026, 6, 17)));
    }

    [Fact]
    public void WrittenOff_HandlesMinimumIntegerQuantityChange()
    {
        var movements = new[]
        {
            new MovementValueLine(MovementType.WriteOff, int.MinValue, 1m, Utc(2026, 6, 15))
        };

        Assert.Equal(2_147_483_648m, LossCalculator.WrittenOff(
            movements,
            Utc(2026, 6, 15),
            Utc(2026, 6, 16)));
    }

    private static DateTime Utc(int year, int month, int day) =>
        new(year, month, day, 0, 0, 0, DateTimeKind.Utc);
}
