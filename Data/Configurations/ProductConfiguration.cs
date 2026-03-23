using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;

namespace ShopEasy.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        // Rule 1 — Table name + schema
        builder.ToTable("Products", "shop");

        // Rule 2 — Price: decimal(18,2)
        builder.Property(p => p.Price)
               .HasColumnType("decimal(18,2)");

        // Rule 3 — IsActive: default true
        builder.Property(p => p.IsActive)
               .HasDefaultValue(true);

        // Rule 4 — DisplayName: computed stored column
        builder.Property(p => p.DisplayName)
               .HasComputedColumnSql("[Name] + ' (' + [SKU] + ')'", stored: true);

        // Rule 5 — Global query filter: only active products
        builder.HasQueryFilter(p => p.IsActive);

        // Rule 6 — SKU unique index + one-to-many with Category (Restrict)
        builder.Property(p => p.SKU)
               .IsRequired()
               .HasMaxLength(50);

        builder.HasIndex(p => p.SKU)
               .IsUnique()
               .HasDatabaseName("IX_Products_SKU");

        builder.HasOne(p => p.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
