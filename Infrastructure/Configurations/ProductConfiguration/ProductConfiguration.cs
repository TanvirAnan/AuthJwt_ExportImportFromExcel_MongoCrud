using Domain.Entities.ProductEntity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations.ProductConfiguration;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
 public void Configure(EntityTypeBuilder<Product> builder)
 {
 builder.HasKey(p => p.Id);
 builder.Property(p => p.Id).ValueGeneratedNever().HasColumnType("uuid");

 builder.Property(p => p.Images)
 .HasConversion(
 v => v == null ? null : string.Join("|", v),
 v => string.IsNullOrEmpty(v) ? null : v.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList());

 builder.Property(p => p.Tags)
 .HasConversion(
 v => v == null ? null : string.Join("|", v),
 v => string.IsNullOrEmpty(v) ? null : v.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList());

 builder.Property(p => p.VariantImages)
 .HasConversion(
 v => v == null ? null : string.Join("|", v),
 v => string.IsNullOrEmpty(v) ? null : v.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList());

 builder.Property(p => p.PriceMRP).HasColumnType("numeric(18,2)");
 builder.Property(p => p.SpecialPrice).HasColumnType("numeric(18,2)");
 builder.Property(p => p.PackageWeightInKg).HasColumnType("numeric(18,3)");
 builder.Property(p => p.PackageLengthInCm).HasColumnType("numeric(18,2)");
 builder.Property(p => p.PackageWidthInCm).HasColumnType("numeric(18,2)");
 builder.Property(p => p.PackageHeightInCm).HasColumnType("numeric(18,2)");

 // Index example
 builder.HasIndex(p => p.Slug);
 }
}
