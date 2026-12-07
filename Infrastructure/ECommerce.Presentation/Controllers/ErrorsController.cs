using ECommerce.Shared.Common;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Presentation.Controllers
{
    /// <summary>Single place that turns a bare status code into the API's error shape.</summary>
    [ApiController]
    [Route("errors/{code:int}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorsController : ControllerBase
    {
        public IActionResult Error(int code)
        {
            var message = code switch
            {
                400 => "The request was invalid.",
                401 => "You need to sign in to do that.",
                403 => "You are not allowed to do that.",
                404 => "The resource was not found.",
                409 => "The request conflicts with the current state.",
                500 => "Something went wrong on our side.",
                _ => "The request could not be completed."
            };

            return new ObjectResult(new ApiErrorResponse { StatusCode = code, Message = message })
            {
                StatusCode = code
            };
        }
    }
}
