using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Abstruction.Services;
using ECommerce.Domain.Models.Ordering;
using ECommerce.Services.Mapping;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Orders;

namespace ECommerce.Services.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<Result<OrderDto>> CreateOrderAsync(
            string buyerEmail, CreateOrderDto dto, CancellationToken cancellationToken = default)
        {
            var basket = await _unitOfWork.Baskets.GetAsync(dto.BasketId, cancellationToken);
            if (basket is null || basket.Items.Count == 0)
            {
                return Result<OrderDto>.Validation(nameof(dto.BasketId), "The basket is empty or no longer exists.");
            }

            var deliveryMethod = await _unitOfWork.Orders.GetDeliveryMethodAsync(dto.DeliveryMethodId, cancellationToken);
            if (deliveryMethod is null)
            {
                return Result<OrderDto>.Validation(nameof(dto.DeliveryMethodId), $"Delivery method {dto.DeliveryMethodId} does not exist.");
            }

            var items = new List<OrderItem>();
            var errors = new List<ApiError>();

            foreach (var basketItem in basket.Items)
            {
                if (basketItem.Quantity <= 0)
                {
                    errors.Add(new ApiError { Field = "Items", Message = $"Quantity for '{basketItem.ProductName}' must be at least 1." });
                    continue;
                }

                // The price is taken from the catalog, not from whatever the basket was holding.
                var product = await _unitOfWork.Products.GetByIdAsync(basketItem.ProductId, cancellationToken);
                if (product is null)
                {
                    errors.Add(new ApiError { Field = "Items", Message = $"Product {basketItem.ProductId} is no longer available." });
                    continue;
                }

                items.Add(new OrderItem
                {
                    ItemOrdered = new ProductItemOrdered
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        PictureUrl = product.PictureUrl
                    },
                    Price = product.Price,
                    Quantity = basketItem.Quantity
                });
            }

            if (errors.Count > 0)
            {
                return Result<OrderDto>.Validation(errors.ToArray());
            }

            var order = new Order
            {
                BuyerEmail = buyerEmail,
                OrderDate = System.DateTimeOffset.UtcNow,
                Status = OrderStatus.Pending,
                ShippingAddress = dto.ShippingAddress.ToEntity(),
                DeliveryMethodId = deliveryMethod.Id,
                Subtotal = items.Sum(item => item.Price * item.Quantity),
                Items = items
            };

            await _unitOfWork.Orders.AddAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // The basket has become an order, so it is emptied.
            if (await _unitOfWork.Baskets.DeleteAsync(basket.Id, cancellationToken))
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            var saved = await _unitOfWork.Orders.GetByIdForBuyerAsync(order.Id, buyerEmail, cancellationToken);
            return Result<OrderDto>.Ok(saved!.ToDto());
        }

        public async Task<Result<IReadOnlyList<OrderDto>>> GetOrdersForUserAsync(
            string buyerEmail, CancellationToken cancellationToken = default)
        {
            var orders = await _unitOfWork.Orders.GetByBuyerAsync(buyerEmail, cancellationToken);
            return Result<IReadOnlyList<OrderDto>>.Ok(orders.Select(order => order.ToDto()).ToList());
        }

        public async Task<Result<OrderDto>> GetOrderAsync(
            int id, string buyerEmail, CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.Orders.GetByIdForBuyerAsync(id, buyerEmail, cancellationToken);
            return order is null
                ? Result<OrderDto>.NotFound($"Order {id} was not found.")
                : Result<OrderDto>.Ok(order.ToDto());
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(
            CancellationToken cancellationToken = default)
        {
            var methods = await _unitOfWork.Orders.GetDeliveryMethodsAsync(cancellationToken);
            return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(methods.Select(method => method.ToDto()).ToList());
        }
    }
}
