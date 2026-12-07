using ECommerce.Domain.Models.Ordering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Persistence.Configurations.OrderConfig
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(order => order.Id);

            builder.Property(order => order.BuyerEmail).HasMaxLength(200).IsRequired();
            builder.Property(order => order.Subtotal).HasColumnType("decimal(10,3)");
            builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(30);

            // The address is part of the order, not a table of its own.
            builder.OwnsOne(order => order.ShippingAddress, address =>
            {
                address.Property(a => a.FirstName).HasColumnName("ShipToFirstName").HasMaxLength(100).IsRequired();
                address.Property(a => a.LastName).HasColumnName("ShipToLastName").HasMaxLength(100).IsRequired();
                address.Property(a => a.Street).HasColumnName("ShipToStreet").HasMaxLength(200).IsRequired();
                address.Property(a => a.City).HasColumnName("ShipToCity").HasMaxLength(100).IsRequired();
                address.Property(a => a.Country).HasColumnName("ShipToCountry").HasMaxLength(100).IsRequired();
                address.Property(a => a.PostalCode).HasColumnName("ShipToPostalCode").HasMaxLength(20).IsRequired();
            });

            builder.HasMany(order => order.Items)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(order => order.DeliveryMethod)
                .WithMany()
                .HasForeignKey(order => order.DeliveryMethodId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(order => order.BuyerEmail);
        }
    }

    public class OrderItemConfigurations : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");
            builder.HasKey(item => item.Id);

            builder.Property(item => item.Price).HasColumnType("decimal(10,3)");

            // Snapshot of the product as it was ordered.
            builder.OwnsOne(item => item.ItemOrdered, product =>
            {
                product.Property(p => p.ProductId).HasColumnName("ProductId");
                product.Property(p => p.ProductName).HasColumnName("ProductName").HasMaxLength(150).IsRequired();
                product.Property(p => p.PictureUrl).HasColumnName("PictureUrl").HasMaxLength(500).IsRequired();
            });
        }
    }

    public class DeliveryMethodConfigurations : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.ToTable("DeliveryMethods");
            builder.HasKey(method => method.Id);

            builder.Property(method => method.ShortName).HasMaxLength(100).IsRequired();
            builder.Property(method => method.DeliveryTime).HasMaxLength(100).IsRequired();
            builder.Property(method => method.Description).HasMaxLength(300).IsRequired();
            builder.Property(method => method.Price).HasColumnType("decimal(10,3)");
        }
    }
}
