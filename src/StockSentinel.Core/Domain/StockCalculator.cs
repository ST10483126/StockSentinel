using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Domain;

/// <summary>Calculates batch stock and validates signed movement quantities.</summary>
public static class StockCalculator
{
    /// <summary>Calculates units on hand from the received quantity and signed movements.</summary>
    /// <param name="quantityReceived">The number of units originally received.</param>
    /// <param name="movementChanges">Signed unit changes; negative values reduce stock.</param>
    /// <returns>The nonnegative on-hand quantity as a 32-bit integer.</returns>
    /// <exception cref="DomainRuleException">The result is negative or exceeds the supported integer quantity.</exception>
    public static int OnHand(int quantityReceived, IEnumerable<int> movementChanges)
    {
        var onHand = (long)quantityReceived + movementChanges.Sum(change => (long)change);

        if (onHand < 0)
        {
            throw new DomainRuleException("Stock on hand cannot be negative.");
        }

        if (onHand > int.MaxValue)
        {
            throw new DomainRuleException("Stock on hand exceeds the supported quantity.");
        }

        return (int)onHand;
    }

    /// <summary>Validates movement sign, adjustment note, and the resulting on-hand quantity.</summary>
    /// <param name="type">The kind of movement to validate.</param>
    /// <param name="quantityChange">The signed number of units changed; negative values reduce stock.</param>
    /// <param name="currentOnHand">The current number of units in the batch.</param>
    /// <param name="note">An optional explanation; adjustments require a nonblank note.</param>
    /// <exception cref="DomainRuleException">The movement violates a stock, sign, type, or note rule.</exception>
    public static void ValidateMovement(
        MovementType type,
        int quantityChange,
        int currentOnHand,
        string? note)
    {
        if (quantityChange == 0)
        {
            throw new DomainRuleException("A stock movement must change the quantity.");
        }

        if (type is MovementType.Sale or MovementType.WriteOff or MovementType.Return
            && quantityChange > 0)
        {
            throw new DomainRuleException($"{type} movements must reduce stock.");
        }

        if (type == MovementType.Adjustment && string.IsNullOrWhiteSpace(note))
        {
            throw new DomainRuleException("An adjustment requires a note.");
        }

        if (type is not (MovementType.Sale or MovementType.WriteOff or MovementType.Return or MovementType.Adjustment))
        {
            throw new DomainRuleException("The movement type is not supported.");
        }

        if ((long)currentOnHand + quantityChange < 0)
        {
            throw new DomainRuleException("Stock on hand cannot be negative.");
        }
    }
}
