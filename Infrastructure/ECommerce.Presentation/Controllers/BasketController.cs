using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Services;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Basket;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Presentation.Controllers
{
    /// <summary>
    /// A basket is keyed by an id the client generates, so a shopper can build one
    /// before creating an account. Prices are re-checked when the order is placed.
    /// </summary>
    [Route("api/[controller]")]
    public class BasketController : BaseApiController
    {
        private readonly IBasketService _basketService;

        public BasketController(IBasketService basketService) => _basketService = basketService;

        [HttpGet]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBasket([FromQuery] string id, CancellationToken cancellationToken)
            => FromResult(await _basketService.GetBasketAsync(id, cancellationToken));

        /// <summary>Creates the basket, or replaces its items when the id already exists.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(BasketDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateOrUpdateBasket([FromBody] BasketDto dto, CancellationToken cancellationToken)
            => FromResult(await _basketService.CreateOrUpdateBasketAsync(dto, cancellationToken));

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteBasket([FromQuery] string id, CancellationToken cancellationToken)
            => NoContentFromResult(await _basketService.DeleteBasketAsync(id, cancellationToken));
    }
}
