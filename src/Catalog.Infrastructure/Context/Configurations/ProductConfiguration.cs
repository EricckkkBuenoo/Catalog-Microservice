using Common.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Catalog.Domain.Products;
using Catalog.Domain.Promotions;

namespace Catalog.Infrastructure.Context.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

/*         builder.Property(p => p.CreatedAt).HasDefaultValueSql("now()");
 */
        builder.Property(p => p.Name).IsRequired().HasMaxLength(60);
        
        builder.Property(p => p.Price)
            .HasConversion(price => price.Value, value => Price.Create(value).Value);

        builder
            .HasOne<Promotion>()
            .WithMany()
            .HasForeignKey(p => p.PromotionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
