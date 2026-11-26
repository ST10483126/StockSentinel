using StockSentinel.Core.Domain;
using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Tests;

public class StockCalculatorTests
{
    [Fact]
    public void OnHand_AddsReceivedQuantityAndMovementChanges()
    {
        Assert.Equal(7, StockCalculator.OnHand(10, [-3]));
    }

    [Fact]
    public void OnHand_AllStockSoldIsZero()
    {
        Assert.Equal(0, StockCalculator.OnHand(10, [-10]));
    }

    [Fact]
    public void OnHand_NegativeResultThrows()
    {
        Assert.Throws<DomainRuleException>(() => StockCalculator.OnHand(10, [-11]));
    }

    [Fact]
    public void ValidateMovement_RejectsSaleBeyondCurrentStock()
    {
        Assert.Throws<DomainRuleException>(() =>
            StockCalculator.ValidateMovement(MovementType.Sale, -11, 10, null));
    }

    [Fact]
    public void ValidateMovement_RejectsPositiveSale()
    {
        Assert.Throws<DomainRuleException>(() =>
            StockCalculator.ValidateMovement(MovementType.Sale, 1, 10, null));
    }

    [Theory]
    [InlineData(MovementType.WriteOff)]
    [InlineData(MovementType.Return)]
    public void ValidateMovement_WriteOffAndReturnMustBeNegative(MovementType type)
    {
        Assert.Throws<DomainRuleException>(() =>
            StockCalculator.ValidateMovement(type, 1, 10, null));
    }

    [Fact]
    public void ValidateMovement_RejectsZeroChange()
    {
        Assert.Throws<DomainRuleException>(() =>
            StockCalculator.ValidateMovement(MovementType.Adjustment, 0, 10, "Counted stock"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void ValidateMovement_AdjustmentRequiresNonBlankNote(string? note)
    {
        Assert.Throws<DomainRuleException>(() =>
            StockCalculator.ValidateMovement(MovementType.Adjustment, 1, 10, note));
    }

    [Fact]
    public void ValidateMovement_AllowsPositiveAdjustmentWithNote()
    {
        StockCalculator.ValidateMovement(MovementType.Adjustment, 1, 10, "Stock count correction");
    }

    [Fact]
    public void ValidateMovement_AllowsNegativeAdjustmentWithNote()
    {
        StockCalculator.ValidateMovement(MovementType.Adjustment, -2, 3, "Damaged stock correction");
    }

    [Fact]
    public void AdjustmentsCanNetToNegativeChangeWithoutNegativeStock()
    {
        StockCalculator.ValidateMovement(MovementType.Adjustment, -2, 3, "Stock count correction");
        StockCalculator.ValidateMovement(MovementType.Adjustment, 1, 1, "Second count correction");

        Assert.Equal(-1, new[] { -2, 1 }.Sum());
        Assert.Equal(2, StockCalculator.OnHand(3, [-2, 1]));
    }

    [Fact]
    public void ValidateMovement_RejectsAnyChangeThatMakesStockNegative()
    {
        Assert.Throws<DomainRuleException>(() =>
            StockCalculator.ValidateMovement(MovementType.Adjustment, -4, 3, "Correction"));
    }
}
