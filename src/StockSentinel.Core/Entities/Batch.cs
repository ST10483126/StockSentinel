namespace StockSentinel.Core.Entities;

/// <summary>A delivery of a product whose quantity, cost, and dates are tracked separately.</summary>
public class Batch
{
    /// <summary>Gets or sets the batch's database identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the required product foreign key.</summary>
    public int ProductId { get; set; }

    /// <summary>Gets or sets the optional supplier foreign key.</summary>
    public int? SupplierId { get; set; }

    /// <summary>Gets or sets the supplier's batch reference.</summary>
    public string BatchNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of units originally received.</summary>
    public int QuantityReceived { get; set; }

    /// <summary>Gets or sets the acquisition cost per unit, represented as a decimal.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the calendar date the delivery was received.</summary>
    public DateOnly ReceivedDate { get; set; }

    /// <summary>Gets or sets the optional calendar expiry date.</summary>
    public DateOnly? ExpiryDate { get; set; }

    /// <summary>Gets or sets the product navigation when it has been loaded.</summary>
    public Product? Product { get; set; }

    /// <summary>Gets or sets the optional supplier navigation when it has been loaded.</summary>
    public Supplier? Supplier { get; set; }
}
