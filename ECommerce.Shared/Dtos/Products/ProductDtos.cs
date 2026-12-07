using System.ComponentModel.DataAnnotations;

namespace ECommerce.Shared.Dtos.Products
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string PictureUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int BrandId { get; set; }
        public string BrandName { get; set; } = string.Empty;
        public int TypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
    }

    public class ProductBrandDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class ProductTypeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class CreateProductDto
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        [Url]
        public string PictureUrl { get; set; } = string.Empty;

        [Range(0.01, 1_000_000)]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int BrandId { get; set; }

        [Range(1, int.MaxValue)]
        public int TypeId { get; set; }
    }

    public class UpdateProductDto : CreateProductDto
    {
    }

    public class CreateBrandDto
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;
    }

    public class UpdateBrandDto : CreateBrandDto
    {
    }

    public class CreateTypeDto
    {
        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;
    }

    public class UpdateTypeDto : CreateTypeDto
    {
    }
}
