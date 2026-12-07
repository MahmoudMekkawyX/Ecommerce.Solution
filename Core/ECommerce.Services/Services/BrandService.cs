using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Abstruction.Services;
using ECommerce.Domain.Models.products;
using ECommerce.Services.Mapping;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Products;

namespace ECommerce.Services.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BrandService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<Result<IReadOnlyList<ProductBrandDto>>> GetBrandsAsync(CancellationToken cancellationToken = default)
        {
            var brands = await _unitOfWork.Brands.GetAllAsync(cancellationToken);
            return Result<IReadOnlyList<ProductBrandDto>>.Ok(brands.Select(brand => brand.ToDto()).ToList());
        }

        public async Task<Result<ProductBrandDto>> GetBrandByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id, cancellationToken);
            return brand is null
                ? Result<ProductBrandDto>.NotFound($"Brand {id} was not found.")
                : Result<ProductBrandDto>.Ok(brand.ToDto());
        }

        public async Task<Result<ProductBrandDto>> CreateBrandAsync(CreateBrandDto dto, CancellationToken cancellationToken = default)
        {
            if (await _unitOfWork.Brands.NameExistsAsync(dto.Name, null, cancellationToken))
            {
                return Result<ProductBrandDto>.Conflict($"A brand named '{dto.Name}' already exists.");
            }

            var brand = new ProductBrand { Name = dto.Name.Trim() };
            await _unitOfWork.Brands.AddAsync(brand, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductBrandDto>.Ok(brand.ToDto());
        }

        public async Task<Result<ProductBrandDto>> UpdateBrandAsync(int id, UpdateBrandDto dto, CancellationToken cancellationToken = default)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id, cancellationToken);
            if (brand is null)
            {
                return Result<ProductBrandDto>.NotFound($"Brand {id} was not found.");
            }

            if (await _unitOfWork.Brands.NameExistsAsync(dto.Name, id, cancellationToken))
            {
                return Result<ProductBrandDto>.Conflict($"A brand named '{dto.Name}' already exists.");
            }

            brand.Name = dto.Name.Trim();
            _unitOfWork.Brands.Update(brand);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductBrandDto>.Ok(brand.ToDto());
        }

        public async Task<Result<bool>> DeleteBrandAsync(int id, CancellationToken cancellationToken = default)
        {
            var brand = await _unitOfWork.Brands.GetByIdAsync(id, cancellationToken);
            if (brand is null)
            {
                return Result<bool>.NotFound($"Brand {id} was not found.");
            }

            if (await _unitOfWork.Products.AnyWithBrandAsync(id, cancellationToken))
            {
                return Result<bool>.Conflict("This brand still has products. Move or delete them first.");
            }

            _unitOfWork.Brands.Delete(brand);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<bool>.Ok(true);
        }
    }
}
