using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Shared.Dtos.Basket
{
    public class BasketItemDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }

        [Required, MaxLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string PictureUrl { get; set; } = string.Empty;

        [Range(0.01, 1_000_000)]
        public decimal Price { get; set; }

        [Range(1, 100)]
        public int Quantity { get; set; }
    }

    public class BasketDto
    {
        /// <summary>Client generated basket key. Send the same value to update an existing basket.</summary>
        [Required, MaxLength(64)]
        public string Id { get; set; } = string.Empty;

        [MinLength(1)]
        public List<BasketItemDto> Items { get; set; } = new();
    }
}
