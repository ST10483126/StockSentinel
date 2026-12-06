namespace StockSentinel.Api.Dtos
{
    public class BatchDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? SupplierName { get; set; }
        public string BatchNumber { get; set; } = string.Empty;
        public int QuantityReceived { get; set; }
        public decimal UnitCost { get; set; }
        public DateOnly? ExpiryDate { get; set; }
    }
}
