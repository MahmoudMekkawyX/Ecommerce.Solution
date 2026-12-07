using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Services;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Presentation.Controllers
{
    /// <summary>Orders belong to the signed-in user; the email in the token decides whose orders are returned.</summary>
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : BaseApiController
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService) => _orderService = orderService;

        [HttpGet("delivery-methods")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(System.Collections.Generic.IReadOnlyList<DeliveryMethodDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDeliveryMethods(CancellationToken cancellationToken)
            => FromResult(await _orderService.GetDeliveryMethodsAsync(cancellationToken));

        [HttpPost]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto, CancellationToken cancellationToken)
        {
            var email = CurrentUserEmail();
            if (email is null)
            {
                return Unauthorized();
            }

            var result = await _orderService.CreateOrderAsync(email, dto, cancellationToken);
            return CreatedFromResult(nameof(GetOrder), new { id = result.Value?.Id }, result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(System.Collections.Generic.IReadOnlyList<OrderDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOrders(CancellationToken cancellationToken)
        {
            var email = CurrentUserEmail();
            if (email is null)
            {
                return Unauthorized();
            }

            return FromResult(await _orderService.GetOrdersForUserAsync(email, cancellationToken));
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrder(int id, CancellationToken cancellationToken)
        {
            var email = CurrentUserEmail();
            if (email is null)
            {
                return Unauthorized();
            }

            return FromResult(await _orderService.GetOrderAsync(id, email, cancellationToken));
        }

        private string? CurrentUserEmail() => User.FindFirstValue(ClaimTypes.Email);
    }
}
