namespace ECommerce.Domain.Models.Basket
{
    public class BasketItem : BaseEntity<int>
    {
        public string ProductName { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int ProductId { get; set; }

        public string CustomerBasketId { get; set; } = null!;
        public CustomerBasket CustomerBasket { get; set; } = null!;
    }
}
