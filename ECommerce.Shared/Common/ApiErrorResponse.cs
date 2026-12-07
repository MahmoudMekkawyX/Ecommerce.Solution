using System.Collections.Generic;

namespace ECommerce.Shared.Common
{
    /// <summary>Body returned for every 4xx/5xx response so clients get one shape.</summary>
    public class ApiErrorResponse
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public IReadOnlyList<ApiError> Errors { get; set; } = new List<ApiError>();
    }
}
