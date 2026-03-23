using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;

namespace ShopEasy.Data.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        // Rule 1 — Table name + schema
        builder.ToTable("Reviews", "shop");

        // Rule 2 — Rating: required | Comment: optional, max 1000
        builder.Property(r => r.Rating)
               .IsRequired();

        builder.Property(r => r.Comment)
               .HasMaxLength(1000);

        // Rule 3 — CreatedAt: default GETUTCDATE()
        builder.Property(r => r.CreatedAt)
               .HasDefaultValueSql("GETUTCDATE()");

        // Rule 4 — Composite index on (ProductId, CustomerId)
        builder.HasIndex(r => new { r.ProductId, r.CustomerId })
               .HasDatabaseName("IX_Reviews_Product_Customer");

        // Rule 5 — Relationship with Product: Cascade delete
        builder.HasOne(r => r.Product)
               .WithMany(p => p.Reviews)
               .HasForeignKey(r => r.ProductId)
               .OnDelete(DeleteBehavior.Cascade);

        // Rule 6 — Relationship with Customer: Restrict (avoid multiple cascade paths)
        builder.HasOne(r => r.Customer)
               .WithMany(c => c.Reviews)
               .HasForeignKey(r => r.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
