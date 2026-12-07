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
    public class TypeService : ITypeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TypeService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<Result<IReadOnlyList<ProductTypeDto>>> GetTypesAsync(CancellationToken cancellationToken = default)
        {
            var types = await _unitOfWork.Types.GetAllAsync(cancellationToken);
            return Result<IReadOnlyList<ProductTypeDto>>.Ok(types.Select(type => type.ToDto()).ToList());
        }

        public async Task<Result<ProductTypeDto>> GetTypeByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var type = await _unitOfWork.Types.GetByIdAsync(id, cancellationToken);
            return type is null
                ? Result<ProductTypeDto>.NotFound($"Type {id} was not found.")
                : Result<ProductTypeDto>.Ok(type.ToDto());
        }

        public async Task<Result<ProductTypeDto>> CreateTypeAsync(CreateTypeDto dto, CancellationToken cancellationToken = default)
        {
            if (await _unitOfWork.Types.NameExistsAsync(dto.Name, null, cancellationToken))
            {
                return Result<ProductTypeDto>.Conflict($"A type named '{dto.Name}' already exists.");
            }

            var type = new ProductType { Name = dto.Name.Trim() };
            await _unitOfWork.Types.AddAsync(type, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductTypeDto>.Ok(type.ToDto());
        }

        public async Task<Result<ProductTypeDto>> UpdateTypeAsync(int id, UpdateTypeDto dto, CancellationToken cancellationToken = default)
        {
            var type = await _unitOfWork.Types.GetByIdAsync(id, cancellationToken);
            if (type is null)
            {
                return Result<ProductTypeDto>.NotFound($"Type {id} was not found.");
            }

            if (await _unitOfWork.Types.NameExistsAsync(dto.Name, id, cancellationToken))
            {
                return Result<ProductTypeDto>.Conflict($"A type named '{dto.Name}' already exists.");
            }

            type.Name = dto.Name.Trim();
            _unitOfWork.Types.Update(type);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductTypeDto>.Ok(type.ToDto());
        }

        public async Task<Result<bool>> DeleteTypeAsync(int id, CancellationToken cancellationToken = default)
        {
            var type = await _unitOfWork.Types.GetByIdAsync(id, cancellationToken);
            if (type is null)
            {
                return Result<bool>.NotFound($"Type {id} was not found.");
            }

            if (await _unitOfWork.Products.AnyWithTypeAsync(id, cancellationToken))
            {
                return Result<bool>.Conflict("This type still has products. Move or delete them first.");
            }

            _unitOfWork.Types.Delete(type);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<bool>.Ok(true);
        }
    }
}
