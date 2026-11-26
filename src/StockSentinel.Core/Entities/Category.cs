namespace StockSentinel.Core.Entities;

/// <summary>A group used to classify products.</summary>
public class Category
{
    /// <summary>Gets or sets the category's database identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the category name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the category is archived instead of active.</summary>
    public bool IsArchived { get; set; }
}
