namespace StockSentinel.Core.Entities;

/// <summary>A supplier that may provide one or more stock batches.</summary>
public class Supplier
{
    /// <summary>Gets or sets the supplier's database identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the supplier name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional supplier phone number.</summary>
    public string? Phone { get; set; }

    /// <summary>Gets or sets whether the supplier is archived instead of active.</summary>
    public bool IsArchived { get; set; }
}
