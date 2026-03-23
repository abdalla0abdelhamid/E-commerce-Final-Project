namespace ShopEasy.Models;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public string SKU { get; set; } = null!;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool IsActive { get; set; }
    public int CategoryId { get; set; }

    // Computed column (stored) - set by DB, no setter needed in logic
    public string? DisplayName { get; set; }

    // Navigation Properties
    public virtual Category Category { get; set; } = null!;
    public virtual ProductImage? ProductImage { get; set; }
    public virtual ICollection<ProductTag> ProductTags { get; set; } = new List<ProductTag>();
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
