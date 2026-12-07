using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Shared.Common;
using ECommerce.Shared.Dtos.Basket;
using ECommerce.Shared.Dtos.Identity;
using ECommerce.Shared.Dtos.Orders;
using ECommerce.Shared.Dtos.Products;

namespace ECommerce.Abstruction.Services
{
    public interface IProductService
    {
        Task<Result<PagedResult<ProductDto>>> GetProductsAsync(ProductQueryParameters parameters, CancellationToken cancellationToken = default);
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<ProductDto>> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
        Task<Result<ProductDto>> UpdateProductAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteProductAsync(int id, CancellationToken cancellationToken = default);
    }

    public interface IBrandService
    {
        Task<Result<IReadOnlyList<ProductBrandDto>>> GetBrandsAsync(CancellationToken cancellationToken = default);
        Task<Result<ProductBrandDto>> GetBrandByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<ProductBrandDto>> CreateBrandAsync(CreateBrandDto dto, CancellationToken cancellationToken = default);
        Task<Result<ProductBrandDto>> UpdateBrandAsync(int id, UpdateBrandDto dto, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteBrandAsync(int id, CancellationToken cancellationToken = default);
    }

    public interface ITypeService
    {
        Task<Result<IReadOnlyList<ProductTypeDto>>> GetTypesAsync(CancellationToken cancellationToken = default);
        Task<Result<ProductTypeDto>> GetTypeByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<Result<ProductTypeDto>> CreateTypeAsync(CreateTypeDto dto, CancellationToken cancellationToken = default);
        Task<Result<ProductTypeDto>> UpdateTypeAsync(int id, UpdateTypeDto dto, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteTypeAsync(int id, CancellationToken cancellationToken = default);
    }

    public interface IBasketService
    {
        Task<Result<BasketDto>> GetBasketAsync(string id, CancellationToken cancellationToken = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto dto, CancellationToken cancellationToken = default);
        Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken cancellationToken = default);
    }

    public interface IOrderService
    {
        Task<Result<OrderDto>> CreateOrderAsync(string buyerEmail, CreateOrderDto dto, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<OrderDto>>> GetOrdersForUserAsync(string buyerEmail, CancellationToken cancellationToken = default);
        Task<Result<OrderDto>> GetOrderAsync(int id, string buyerEmail, CancellationToken cancellationToken = default);
        Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(CancellationToken cancellationToken = default);
    }

    public interface IAuthService
    {
        Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);
        Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
        Task<Result<UserDto>> GetUserAsync(string email, CancellationToken cancellationToken = default);
    }

    public interface ITokenService
    {
        (string Token, System.DateTimeOffset ExpiresAt) CreateToken(Domain.Models.Identity.AppUser user);
    }
}
