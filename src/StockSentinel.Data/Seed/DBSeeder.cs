using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using StockSentinel.Core.Entities;

namespace StockSentinel.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            // 1. Check if data already exists to prevent duplicates on every app startup
            if (await context.Products.AnyAsync())
            {
                return;
            }

            // 2. Create Categories
            var catDairy = new Category { Name = "Dairy & Eggs", IsArchived = false };
            var catBakery = new Category { Name = "Bakery", IsArchived = false };
            var catBeverages = new Category { Name = "Beverages", IsArchived = false };

            context.Categories.AddRange(catDairy, catBakery, catBeverages);

            // 3. Create Suppliers
            var supplierClover = new Supplier { Name = "Clover SA", Phone = "0800 123 456", IsArchived = false };
            var supplierAlbany = new Supplier { Name = "Albany Bakeries", Phone = "0800 987 654", IsArchived = false };

            context.Suppliers.AddRange(supplierClover, supplierAlbany);

            // Save changes here so the database generates the IDs for Categories and Suppliers
            await context.SaveChangesAsync();

            // 4. Create Products (linking to the Categories we just made)
            var prodMilk = new Product { Name = "Clover Fresh Milk 2L", CategoryId = catDairy.Id, IsArchived = false };
            var prodBread = new Product { Name = "Albany White Bread", CategoryId = catBakery.Id, IsArchived = false };
            var prodCoke = new Product { Name = "Coca-Cola 2L", CategoryId = catBeverages.Id, IsArchived = false };

            context.Products.AddRange(prodMilk, prodBread, prodCoke);

            // Save changes to generate Product IDs
            await context.SaveChangesAsync();

            // 5. Create Batches (linking to Products and Suppliers)
            var batches = new List<Batch>
            {
                new Batch
                {
                    ProductId = prodMilk.Id,
                    SupplierId = supplierClover.Id,
                    BatchNumber = "MILK-001",
                    QuantityReceived = 50,
                    UnitCost = 32.50m,
                    ReceivedDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-2)),
                    ExpiryDate = DateOnly.FromDateTime(DateTime.Now.AddDays(5)) // Expiring soon!
                },
                new Batch
                {
                    ProductId = prodBread.Id,
                    SupplierId = supplierAlbany.Id,
                    BatchNumber = "BRD-992",
                    QuantityReceived = 30,
                    UnitCost = 18.99m,
                    ReceivedDate = DateOnly.FromDateTime(DateTime.Now.AddDays(-1)),
                    ExpiryDate = DateOnly.FromDateTime(DateTime.Now.AddDays(3)) // Expiring soon!
                },
                new Batch
                {
                    ProductId = prodCoke.Id,
                    SupplierId = null, // Coke has no specific supplier in this test data
                    BatchNumber = "COKE-2026",
                    QuantityReceived = 100,
                    UnitCost = 22.00m,
                    ReceivedDate = DateOnly.FromDateTime(DateTime.Now),
                    ExpiryDate = DateOnly.FromDateTime(DateTime.Now.AddMonths(6)) // Safe
                }
            };

            context.Batches.AddRange(batches);

            // Final save for the batches
            await context.SaveChangesAsync();
        }
    }
}