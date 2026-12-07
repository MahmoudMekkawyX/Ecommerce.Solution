using ECommerce.Domain.Models.Basket;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Persistence.Configurations.BasketConfig
{
    public class CustomerBasketConfigurations : IEntityTypeConfiguration<CustomerBasket>
    {
        public void Configure(EntityTypeBuilder<CustomerBasket> builder)
        {
            builder.ToTable("Baskets");
            builder.HasKey(basket => basket.Id);

            builder.HasMany(basket => basket.Items)
                .WithOne(item => item.CustomerBasket)
                .HasForeignKey(item => item.CustomerBasketId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class BasketItemConfigurations : IEntityTypeConfiguration<BasketItem>
    {
        public void Configure(EntityTypeBuilder<BasketItem> builder)
        {
            builder.ToTable("BasketItems");
            builder.HasKey(item => item.Id);

            builder.Property(item => item.ProductName).HasMaxLength(150).IsRequired();
            builder.Property(item => item.PictureUrl).HasMaxLength(500).IsRequired();
            builder.Property(item => item.Price).HasColumnType("decimal(10,3)");
            builder.Property(item => item.CustomerBasketId).HasMaxLength(64).IsRequired();
        }
    }
}
