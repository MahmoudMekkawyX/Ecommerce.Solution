namespace ECommerce.Shared.Common
{
    public class ProductQueryParameters
    {
        private const int MaxPageSize = 50;
        private int _pageSize = 10;

        public int PageIndex { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value <= 0 ? 10 : (value > MaxPageSize ? MaxPageSize : value);
        }

        public string? Search { get; set; }
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }

        /// <summary>priceAsc | priceDesc | nameAsc | nameDesc | newest</summary>
        public string? Sort { get; set; }
    }
}
