namespace StockSentinel.Core.Entities;

public class Batch
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int? SupplierId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int QuantityReceived { get; set; }
    public decimal UnitCost { get; set; }
    public DateOnly ReceivedDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }
    public Product? Product { get; set; }
    public Supplier? Supplier { get; set; }
}
