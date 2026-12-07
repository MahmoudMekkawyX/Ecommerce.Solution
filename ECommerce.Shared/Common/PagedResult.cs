using System.Collections.Generic;

namespace ECommerce.Shared.Common
{
    public class PagedResult<T>
    {
        public int PageIndex { get; init; }
        public int PageSize { get; init; }
        public int Count { get; init; }
        public IReadOnlyList<T> Data { get; init; } = new List<T>();
    }
}
