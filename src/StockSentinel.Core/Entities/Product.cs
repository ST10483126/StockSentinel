namespace StockSentinel.Core.Entities;

/// <summary>A stock item definition classified by a category.</summary>
public class Product
{
    /// <summary>Gets or sets the product's database identifier.</summary>
    public int Id { get; set; }

    /// <summary>Gets or sets the product name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the required category foreign key.</summary>
    public int CategoryId { get; set; }

    /// <summary>Gets or sets whether the product is archived instead of active.</summary>
    public bool IsArchived { get; set; }

    /// <summary>Gets or sets the category navigation when it has been loaded.</summary>
    public Category? Category { get; set; }
}
