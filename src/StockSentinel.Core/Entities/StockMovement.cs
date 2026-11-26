namespace StockSentinel.Core.Entities;

/// <summary>A signed quantity change recorded against one batch.</summary>
public class StockMovement
{
    /// <summary>Gets or sets the movement's database identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the required batch foreign key.</summary>
    public int BatchId { get; set; }

    /// <summary>Gets or sets the kind of stock movement.</summary>
    public MovementType MovementType { get; set; }

    /// <summary>
    /// Gets or sets the signed unit change: negative values decrease stock and positive values increase it.
    /// Sale, WriteOff, and Return changes are expected to be negative.
    /// </summary>
    public int QuantityChange { get; set; }

    /// <summary>Gets or sets the movement timestamp, which the application convention treats as UTC.</summary>
    public DateTime OccurredAtUtc { get; set; }

    /// <summary>Gets or sets an optional explanation, required by the domain rule for adjustments.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets the batch navigation when it has been loaded.</summary>
    public Batch? Batch { get; set; }
}
