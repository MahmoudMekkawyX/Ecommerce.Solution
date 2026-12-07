using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Abstruction.Services;
using ECommerce.Services.Mapping;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Basket;

namespace ECommerce.Services.Services
{
    /// <summary>
    /// The basket is a draft: prices are checked again when the order is created, so a stale
    /// basket can never lock in an old price.
    /// </summary>
    public class BasketService : IBasketService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BasketService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<Result<BasketDto>> GetBasketAsync(string id, CancellationToken cancellationToken = default)
        {
            var basket = await _unitOfWork.Baskets.GetAsync(id, cancellationToken);
            return basket is null
                ? Result<BasketDto>.NotFound($"Basket '{id}' was not found.")
                : Result<BasketDto>.Ok(basket.ToDto());
        }

        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto dto, CancellationToken cancellationToken = default)
        {
            var errors = new List<ApiError>();

            foreach (var item in dto.Items)
            {
                if (!await _unitOfWork.Products.ExistsAsync(item.ProductId, cancellationToken))
                {
                    errors.Add(new ApiError { Field = nameof(item.ProductId), Message = $"Product {item.ProductId} does not exist." });
                }
            }

            if (errors.Count > 0)
            {
                return Result<BasketDto>.Validation(errors.ToArray());
            }

            var saved = await _unitOfWork.Baskets.AddOrUpdateAsync(dto.ToEntity(), cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<BasketDto>.Ok(saved.ToDto());
        }

        public async Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken cancellationToken = default)
        {
            var deleted = await _unitOfWork.Baskets.DeleteAsync(id, cancellationToken);
            if (deleted)
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return deleted
                ? Result<bool>.Ok(true)
                : Result<bool>.NotFound($"Basket '{id}' was not found.");
        }
    }
}
