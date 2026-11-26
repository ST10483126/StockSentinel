namespace StockSentinel.Core.Entities;

/// <summary>Identifies why a batch's on-hand quantity changed.</summary>
public enum MovementType
{
    /// <summary>A sale that reduces stock.</summary>
    Sale,

    /// <summary>A write-off that reduces stock.</summary>
    WriteOff,

    /// <summary>A return movement, recorded as a negative quantity change by the current rule.</summary>
    Return,

    /// <summary>A counted-stock correction that may increase or decrease stock and requires a note.</summary>
    Adjustment
}
