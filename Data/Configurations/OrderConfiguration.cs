using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;

namespace ShopEasy.Data.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // Rule 1 — Table name + schema
        builder.ToTable("Orders", "shop");

        // Rule 2 — Status: stored as string, max 30, default Pending
        builder.Property(o => o.Status)
               .HasConversion<string>()
               .HasMaxLength(30)
               .HasDefaultValue(OrderStatus.Pending);

        // Rule 3 — TotalAmount: decimal(18,2)
        builder.Property(o => o.TotalAmount)
               .HasColumnType("decimal(18,2)");

        // Rule 4 — PlacedAt: default GETUTCDATE()
        builder.Property(o => o.PlacedAt)
               .HasDefaultValueSql("GETUTCDATE()");

        // Rule 5 — Filtered index on Pending status
        builder.HasIndex(o => o.Status)
               .HasFilter("[Status] = 'Pending'")
               .HasDatabaseName("IX_Orders_PendingStatus");

        // Rule 6 — One-to-many with Customer, Restrict delete
        builder.HasOne(o => o.Customer)
               .WithMany(c => c.Orders)
               .HasForeignKey(o => o.CustomerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
