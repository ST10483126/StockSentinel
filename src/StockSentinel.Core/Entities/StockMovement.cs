namespace StockSentinel.Core.Entities;

public class StockMovement
{
    public int Id { get; set; }
    public int BatchId { get; set; }
    public MovementType MovementType { get; set; }
    public int QuantityChange { get; set; }
    public DateOnly MovementDate { get; set; }
    public Batch? Batch { get; set; }
}
