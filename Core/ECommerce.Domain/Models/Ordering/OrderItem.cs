namespace ECommerce.Domain.Models.Ordering
{
    public class OrderItem : BaseEntity<int>
    {
        public ProductItemOrdered ItemOrdered { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
