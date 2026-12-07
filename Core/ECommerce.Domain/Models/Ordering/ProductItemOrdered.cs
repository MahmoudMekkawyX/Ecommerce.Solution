namespace ECommerce.Domain.Models.Ordering
{
    /// <summary>
    /// Snapshot of the product at the moment it was ordered, so the order keeps its
    /// name, picture and price even if the product is edited or removed later.
    /// Owned by <see cref="OrderItem"/>.
    /// </summary>
    public class ProductItemOrdered
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string PictureUrl { get; set; } = null!;
    }
}
