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
    public class TypesController : BaseApiController
    {
        private readonly ITypeService _typeService;

        public TypesController(ITypeService typeService) => _typeService = typeService;

        [HttpGet]
        [ProducesResponseType(typeof(System.Collections.Generic.IReadOnlyList<ProductTypeDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTypes(CancellationToken cancellationToken)
            => FromResult(await _typeService.GetTypesAsync(cancellationToken));

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ProductTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetType(int id, CancellationToken cancellationToken)
            => FromResult(await _typeService.GetTypeByIdAsync(id, cancellationToken));

        [HttpPost]
        [Authorize]
        [ProducesResponseType(typeof(ProductTypeDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateType([FromBody] CreateTypeDto dto, CancellationToken cancellationToken)
        {
            var result = await _typeService.CreateTypeAsync(dto, cancellationToken);
            return CreatedFromResult(nameof(GetType), new { id = result.Value?.Id }, result);
        }

        [HttpPut("{id:int}")]
        [Authorize]
        [ProducesResponseType(typeof(ProductTypeDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateType(int id, [FromBody] UpdateTypeDto dto, CancellationToken cancellationToken)
            => FromResult(await _typeService.UpdateTypeAsync(id, dto, cancellationToken));

        [HttpDelete("{id:int}")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeleteType(int id, CancellationToken cancellationToken)
            => NoContentFromResult(await _typeService.DeleteTypeAsync(id, cancellationToken));
    }
}
