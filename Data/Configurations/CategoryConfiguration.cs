using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;

namespace ShopEasy.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        // Rule 1 — Table name + schema
        builder.ToTable("Categories", "shop");

        // Rule 2 — Name, Slug: required + max lengths
        builder.Property(c => c.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(c => c.Slug)
               .IsRequired()
               .HasMaxLength(120);

        // Rule 3 — Unique index on Slug
        builder.HasIndex(c => c.Slug)
               .IsUnique()
               .HasDatabaseName("IX_Categories_Slug");

        // Rule 4 — Ignore InternalNotes property
        builder.Ignore(c => c.InternalNotes);

        // Rule 5 — Self-referencing one-to-many with Restrict on delete
        builder.HasOne(c => c.ParentCategory)
               .WithMany(c => c.SubCategories)
               .HasForeignKey(c => c.ParentCategoryId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
