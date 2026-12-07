using System.Collections.Generic;
using System.Linq;
using ECommerce.Domain.Models.Basket;
using ECommerce.Domain.Models.Ordering;
using ECommerce.Domain.Models.products;
using ECommerce.Shared.Dtos.Basket;
using ECommerce.Shared.Dtos.Orders;
using ECommerce.Shared.Dtos.Products;

namespace ECommerce.Services.Mapping
{
    /// <summary>Explicit entity to DTO mapping, kept in one place so the services stay readable.</summary>
    public static class MappingExtensions
    {
        public static ProductDto ToDto(this Product product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            PictureUrl = product.PictureUrl,
            Price = product.Price,
            BrandId = product.BrandId,
            BrandName = product.Brand?.Name ?? string.Empty,
            TypeId = product.TypeId,
            TypeName = product.Type?.Name ?? string.Empty
        };

        public static Product ToEntity(this CreateProductDto dto) => new()
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            PictureUrl = dto.PictureUrl.Trim(),
            Price = dto.Price,
            BrandId = dto.BrandId,
            TypeId = dto.TypeId
        };

        public static void ApplyTo(this CreateProductDto dto, Product product)
        {
            product.Name = dto.Name.Trim();
            product.Description = dto.Description.Trim();
            product.PictureUrl = dto.PictureUrl.Trim();
            product.Price = dto.Price;
            product.BrandId = dto.BrandId;
            product.TypeId = dto.TypeId;
        }

        public static ProductBrandDto ToDto(this ProductBrand brand) => new() { Id = brand.Id, Name = brand.Name };

        public static ProductTypeDto ToDto(this ProductType type) => new() { Id = type.Id, Name = type.Name };

        public static BasketDto ToDto(this CustomerBasket basket) => new()
        {
            Id = basket.Id,
            Items = basket.Items.Select(item => new BasketItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                PictureUrl = item.PictureUrl,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList()
        };

        public static CustomerBasket ToEntity(this BasketDto dto) => new()
        {
            Id = dto.Id,
            Items = dto.Items.Select(item => new BasketItem
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName.Trim(),
                PictureUrl = item.PictureUrl.Trim(),
                Price = item.Price,
                Quantity = item.Quantity,
                CustomerBasketId = dto.Id
            }).ToList()
        };

        public static Address ToEntity(this AddressDto dto) => new()
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Street = dto.Street.Trim(),
            City = dto.City.Trim(),
            Country = dto.Country.Trim(),
            PostalCode = dto.PostalCode.Trim()
        };

        public static AddressDto ToDto(this Address address) => new()
        {
            FirstName = address.FirstName,
            LastName = address.LastName,
            Street = address.Street,
            City = address.City,
            Country = address.Country,
            PostalCode = address.PostalCode
        };

        public static DeliveryMethodDto ToDto(this DeliveryMethod method) => new()
        {
            Id = method.Id,
            ShortName = method.ShortName,
            DeliveryTime = method.DeliveryTime,
            Description = method.Description,
            Price = method.Price
        };

        public static OrderDto ToDto(this Order order)
        {
            var items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ItemOrdered.ProductId,
                ProductName = item.ItemOrdered.ProductName,
                PictureUrl = item.ItemOrdered.PictureUrl,
                Price = item.Price,
                Quantity = item.Quantity
            }).ToList();

            var deliveryPrice = order.DeliveryMethod?.Price ?? 0m;

            return new OrderDto
            {
                Id = order.Id,
                BuyerEmail = order.BuyerEmail,
                OrderDate = order.OrderDate,
                Status = order.Status.ToString(),
                ShippingAddress = order.ShippingAddress.ToDto(),
                DeliveryMethod = order.DeliveryMethod?.ShortName,
                DeliveryPrice = deliveryPrice,
                Subtotal = order.Subtotal,
                Total = order.Subtotal + deliveryPrice,
                Items = items
            };
        }
    }
}
