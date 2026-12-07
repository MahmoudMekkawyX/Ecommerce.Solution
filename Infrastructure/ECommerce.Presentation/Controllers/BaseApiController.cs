using System.Collections.Generic;
using System.Linq;
using ECommerce.Shared.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Presentation.Controllers
{
    /// <summary>
    /// Shared plumbing: every controller answers with the same shape, and a failed
    /// <see cref="Result{T}"/> is turned into the status code its kind stands for.
    /// </summary>
    [ApiController]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult FromResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return Ok(result.Value);
            }

            var body = new ApiErrorResponse
            {
                StatusCode = StatusCodeFor(result.ErrorKind),
                Message = result.Errors.FirstOrDefault()?.Message ?? "The request could not be completed.",
                Errors = result.Errors.ToList()
            };

            return new ObjectResult(body) { StatusCode = body.StatusCode };
        }

        protected IActionResult CreatedFromResult<T>(string actionName, object? routeValues, Result<T> result)
        {
            if (!result.IsSuccess)
            {
                return FromResult(result);
            }

            return CreatedAtAction(actionName, routeValues, result.Value);
        }

        protected IActionResult NoContentFromResult(Result<bool> result)
            => result.IsSuccess ? NoContent() : FromResult(result);

        private static int StatusCodeFor(ErrorKind kind) => kind switch
        {
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status400BadRequest
        };

        protected static IEnumerable<ApiError> EmptyErrors => Enumerable.Empty<ApiError>();
    }
}
