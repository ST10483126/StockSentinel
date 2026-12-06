using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockSentinel.Api.Dtos;
using StockSentinel.Data;

namespace StockSentinel.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BatchesController : ControllerBase
{
    private readonly AppDbContext _context;

    // Dependency Injection gives us the database context
    public BatchesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/batches
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BatchDto>>> GetBatches()
    {
        // We use LINQ to fetch the batches and join the product/supplier names
        var batches = await _context.Batches
            .Include(b => b.Product)
            .Include(b => b.Supplier)
            .Select(b => new BatchDto
            {
                Id = b.Id,
                ProductName = b.Product.Name,
                SupplierName = b.Supplier != null ? b.Supplier.Name : "N/A",
                BatchNumber = b.BatchNumber,public DateOnly? ExpiryDate { get; set; }public DateOnly? ExpiryDate { get; set; }public DateOnly? ExpiryDate { get; set; }
                QuantityReceived = b.QuantityReceived,
                UnitCost = b.UnitCost,
                ExpiryDate = b.ExpiryDate
            })
            .ToListAsync();

        return Ok(batches);
    }
}