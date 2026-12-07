using System;
using System.Collections.Generic;

namespace ECommerce.Domain.Models.Ordering
{
    public class Order : BaseEntity<int>
    {
        public string BuyerEmail { get; set; } = null!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public Address ShippingAddress { get; set; } = null!;

        public int? DeliveryMethodId { get; set; }
        public DeliveryMethod? DeliveryMethod { get; set; }

        public decimal Subtotal { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}
