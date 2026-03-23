using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;

namespace ShopEasy.Data.Configurations;

public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
{
    public void Configure(EntityTypeBuilder<Discount> builder)
    {
        // Rule 1 — Table name + schema
        builder.ToTable("Discounts", "shop");

        // Rule 2 — Define sequence: starts at 1000, increments by 1
        builder.HasSequence<int>("DiscountSeq", schema: "shop")
               .StartsAt(1000)
               .IncrementsBy(1);

        // Rule 3 — DiscountId default value from sequence
        builder.Property(d => d.DiscountId)
               .HasDefaultValueSql("NEXT VALUE FOR shop.DiscountSeq");

        // Rule 4 — Code: required, max 30 + unique index
        builder.Property(d => d.Code)
               .IsRequired()
               .HasMaxLength(30);

        builder.HasIndex(d => d.Code)
               .IsUnique()
               .HasDatabaseName("IX_Discounts_Code");

        // Rule 5 — Percentage: decimal(5,2)
        builder.Property(d => d.Percentage)
               .HasColumnType("decimal(5,2)");

        // Rule 6 — IsActive: default true | MaxUses: default 100
        builder.Property(d => d.IsActive)
               .HasDefaultValue(true);

        builder.Property(d => d.MaxUses)
               .HasDefaultValue(100);
    }
}
