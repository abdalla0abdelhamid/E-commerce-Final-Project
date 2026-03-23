using Microsoft.EntityFrameworkCore;
using ShopEasy.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ShopEasy.Data;

public static class DataSeeder
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    // US-003: Seed all data from JSON files in dependency order
    public static async Task SeedAsync(AppDbContext context)
    {
        // Check idempotency — skip if already seeded
        if (await context.Customers.AnyAsync())
        {
            Console.WriteLine("Database already seeded. Skipping...");
            return;
        }

        Console.WriteLine("Starting data seeding...");

        // Use a transaction for all seeding
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            // 1. Categories (no FK dependencies)
            await SeedEntityAsync<Category>(context, "categories.json",
                data => context.Categories.AddRangeAsync(data));

            // 2. Customers (no FK dependencies)
            await SeedEntityAsync<Customer>(context, "customers.json",
                data => context.Customers.AddRangeAsync(data));

            await context.SaveChangesAsync();

            // 3. CustomerProfiles (depends on Customers)
            await SeedEntityAsync<CustomerProfile>(context, "customerProfiles.json",
                data => context.CustomerProfiles.AddRangeAsync(data));

            // 4. Products (depends on Categories)
            await SeedEntityAsync<Product>(context, "products.json",
                data => context.Products.AddRangeAsync(data));

            // 5. Tags (no FK dependencies)
            await SeedEntityAsync<Tag>(context, "tags.json",
                data => context.Tags.AddRangeAsync(data));

            await context.SaveChangesAsync();

            // 6. ProductTags (depends on Products + Tags)
            await SeedEntityAsync<ProductTag>(context, "productTags.json",
                data => context.ProductTags.AddRangeAsync(data));

            // 7. Orders (depends on Customers)
            await SeedOrdersAsync(context);

            await context.SaveChangesAsync();

            // 8. OrderItems (depends on Orders + Products)
            await SeedEntityAsync<OrderItem>(context, "orderItems.json",
                data => context.OrderItems.AddRangeAsync(data));

            // 9. Payments (depends on Orders)
            await SeedEntityAsync<Payment>(context, "payments.json",
                data => context.Payments.AddRangeAsync(data));

            // 10. Reviews (depends on Products + Customers)
            await SeedEntityAsync<Review>(context, "reviews.json",
                data => context.Reviews.AddRangeAsync(data));

            // 11. Discounts (standalone)
            await SeedEntityAsync<Discount>(context, "discounts.json",
                data => context.Discounts.AddRangeAsync(data));

            await context.SaveChangesAsync();
            await transaction.CommitAsync();

            Console.WriteLine("Seeding completed successfully!");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Console.WriteLine($"Seeding failed: {ex.Message}");
            throw;
        }
    }

    private static async Task SeedEntityAsync<T>(
        AppDbContext context,
        string fileName,
        Func<List<T>, Task> addRange) where T : class
    {
        var filePath = Path.Combine("JsonData", fileName);

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Warning: {fileName} not found at {filePath}");
            return;
        }

        var json = await File.ReadAllTextAsync(filePath);
        var data = JsonSerializer.Deserialize<List<T>>(json, _options);

        if (data is null || data.Count == 0)
        {
            Console.WriteLine($"Warning: {fileName} is empty or could not be deserialized.");
            return;
        }

        await addRange(data);
        Console.WriteLine($"  Seeded {data.Count} records from {fileName}");
    }

    // Orders need special handling because Status is an enum stored as string
    private static async Task SeedOrdersAsync(AppDbContext context)
    {
        var filePath = Path.Combine("JsonData", "orders.json");

        if (!File.Exists(filePath))
        {
            Console.WriteLine("Warning: orders.json not found");
            return;
        }

        var json = await File.ReadAllTextAsync(filePath);

        // Deserialize using a DTO to handle string status from JSON
        var rawOrders = JsonSerializer.Deserialize<List<OrderDto>>(json, _options);

        if (rawOrders is null || rawOrders.Count == 0) return;

        var orders = rawOrders.Select(o => new Order
        {
            OrderId    = o.OrderId,
            CustomerId = o.CustomerId,
            Status     = Enum.TryParse<OrderStatus>(o.Status, out var status)
                             ? status
                             : OrderStatus.Pending,
            TotalAmount = o.TotalAmount,
            PlacedAt    = o.PlacedAt,
            ShippedAt   = o.ShippedAt
        }).ToList();

        await context.Orders.AddRangeAsync(orders);
        Console.WriteLine($"  Seeded {orders.Count} records from orders.json");
    }

    // DTO for deserializing orders from JSON (Status as plain string)
    private class OrderDto
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; }
        public DateTime PlacedAt { get; set; }
        public DateTime? ShippedAt { get; set; }
    }
}
