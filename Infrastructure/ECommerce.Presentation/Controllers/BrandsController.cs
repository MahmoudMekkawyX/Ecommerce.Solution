using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Services;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Presentation.Controllers
{
    [Route("api/[controller]")]
    public class BrandsController : BaseApiController
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService) => _brandService = brandService;

        [HttpGet]
        [ProducesResponseType(typeof(System.Collections.Generic.IReadOnlyList<ProductBrandDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetBrands(CancellationToken cancellationToken)
            => FromResult(await _brandService.GetBrandsAsync(cancellationToken));

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductBrandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBrand(int id, CancellationToken cancellationToken)
            => FromResult(await _brandService.GetBrandByIdAsync(id, cancellationToken));

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ProductBrandDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateBrand([FromBody] CreateBrandDto dto, CancellationToken cancellationToken)
        {
            var result = await _brandService.CreateBrandAsync(dto, cancellationToken);
            return CreatedFromResult(nameof(GetBrand), new { id = result.Value?.Id }, result);
        }

        [HttpPut("{id:int}")]
        [Authorize]
        [ProducesResponseType(typeof(ProductBrandDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateBrand(int id, [FromBody] UpdateBrandDto dto, CancellationToken cancellationToken)
            => FromResult(await _brandService.UpdateBrandAsync(id, dto, cancellationToken));

        [HttpDelete("{id:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteBrand(int id, CancellationToken cancellationToken)
            => NoContentFromResult(await _brandService.DeleteBrandAsync(id, cancellationToken));
    }
}
