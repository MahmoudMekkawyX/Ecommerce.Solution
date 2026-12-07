using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Abstruction.Services;
using ECommerce.Services.Mapping;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Products;

namespace ECommerce.Services.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<Result<PagedResult<ProductDto>>> GetProductsAsync(
            ProductQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            var (items, totalCount) = await _unitOfWork.Products.GetPagedAsync(parameters, cancellationToken);

            return Result<PagedResult<ProductDto>>.Ok(new PagedResult<ProductDto>
            {
                PageIndex = parameters.PageIndex,
                PageSize = parameters.PageSize,
                Count = totalCount,
                Data = items.Select(product => product.ToDto()).ToList()
            });
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _unitOfWork.Products.GetWithDetailsAsync(id, cancellationToken);

            return product is null
                ? Result<ProductDto>.NotFound($"Product {id} was not found.")
                : Result<ProductDto>.Ok(product.ToDto());
        }

        public async Task<Result<ProductDto>> CreateProductAsync(
            CreateProductDto dto, CancellationToken cancellationToken = default)
        {
            var validation = await ValidateCatalogReferencesAsync(dto, null, cancellationToken);
            if (!validation.IsSuccess)
            {
                return Result<ProductDto>.Validation(validation.Errors.ToArray());
            }

            var product = dto.ToEntity();
            await _unitOfWork.Products.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var created = await _unitOfWork.Products.GetWithDetailsAsync(product.Id, cancellationToken);
            return Result<ProductDto>.Ok(created!.ToDto());
        }

        public async Task<Result<ProductDto>> UpdateProductAsync(
            int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
            if (product is null)
            {
                return Result<ProductDto>.NotFound($"Product {id} was not found.");
            }

            var validation = await ValidateCatalogReferencesAsync(dto, id, cancellationToken);
            if (!validation.IsSuccess)
            {
                return Result<ProductDto>.Validation(validation.Errors.ToArray());
            }

            dto.ApplyTo(product);
            _unitOfWork.Products.Update(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var updated = await _unitOfWork.Products.GetWithDetailsAsync(id, cancellationToken);
            return Result<ProductDto>.Ok(updated!.ToDto());
        }

        public async Task<Result<bool>> DeleteProductAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
            if (product is null)
            {
                return Result<bool>.NotFound($"Product {id} was not found.");
            }

            _unitOfWork.Products.Delete(product);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<bool>.Ok(true);
        }

        /// <summary>Brand and type must exist, and the product name must be unique.</summary>
        private async Task<Result<bool>> ValidateCatalogReferencesAsync(
            CreateProductDto dto, int? excludeId, CancellationToken cancellationToken)
        {
            var errors = new List<ApiError>();

            if (!await _unitOfWork.Brands.ExistsAsync(dto.BrandId, cancellationToken))
            {
                errors.Add(new ApiError { Field = nameof(dto.BrandId), Message = $"Brand {dto.BrandId} does not exist." });
            }

            if (!await _unitOfWork.Types.ExistsAsync(dto.TypeId, cancellationToken))
            {
                errors.Add(new ApiError { Field = nameof(dto.TypeId), Message = $"Type {dto.TypeId} does not exist." });
            }

            if (await _unitOfWork.Products.NameExistsAsync(dto.Name, excludeId, cancellationToken))
            {
                errors.Add(new ApiError { Field = nameof(dto.Name), Message = "Another product already uses this name." });
            }

            return errors.Count == 0 ? Result<bool>.Ok(true) : Result<bool>.Validation(errors.ToArray());
        }
    }
}
