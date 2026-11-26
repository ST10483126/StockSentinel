using StockSentinel.Core.Entities;

namespace StockSentinel.Core.Domain;

public static class StockCalculator
{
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
