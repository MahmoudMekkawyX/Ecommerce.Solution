using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Domain.Models.Basket;
using ECommerce.Domain.Models.Identity;
using ECommerce.Domain.Models.Ordering;
using ECommerce.Domain.Models.products;
using ECommerce.Shared.Common;

namespace ECommerce.Abstruction.Repositories
{
    /// <summary>CRUD shared by every aggregate.</summary>
    public interface IGenericRepository<TEntity, TKey> where TEntity : class
    {
        Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(TKey id, CancellationToken cancellationToken = default);
        Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
        void Update(TEntity entity);
        void Delete(TEntity entity);
    }

    public interface IProductRepository : IGenericRepository<Product, int>
    {
        /// <summary>Paged, filtered and sorted catalog query. Returns the page and the total match count.</summary>
        Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
            ProductQueryParameters parameters, CancellationToken cancellationToken = default);

        /// <summary>Single product with its brand and type loaded.</summary>
        Task<Product?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);

        Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);

        Task<bool> AnyWithBrandAsync(int brandId, CancellationToken cancellationToken = default);

        Task<bool> AnyWithTypeAsync(int typeId, CancellationToken cancellationToken = default);
    }

    public interface IBrandRepository : IGenericRepository<ProductBrand, int>
    {
        Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);
    }

    public interface ITypeRepository : IGenericRepository<ProductType, int>
    {
        Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);
    }

    public interface IBasketRepository
    {
        Task<CustomerBasket?> GetAsync(string id, CancellationToken cancellationToken = default);
        Task<CustomerBasket> AddOrUpdateAsync(CustomerBasket basket, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
    }

    public interface IOrderRepository
    {
        Task AddAsync(Order order, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Order>> GetByBuyerAsync(string buyerEmail, CancellationToken cancellationToken = default);
        Task<Order?> GetByIdForBuyerAsync(int id, string buyerEmail, CancellationToken cancellationToken = default);
        Task<DeliveryMethod?> GetDeliveryMethodAsync(int id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync(CancellationToken cancellationToken = default);
    }

    public interface IUserRepository
    {
        Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<AppUser?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);
        Task AddAsync(AppUser user, CancellationToken cancellationToken = default);
    }

    /// <summary>Hands out the repositories that share one <c>StoreDbContext</c> and commits them together.</summary>
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        IBrandRepository Brands { get; }
        ITypeRepository Types { get; }
        IBasketRepository Baskets { get; }
        IOrderRepository Orders { get; }
        IUserRepository Users { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
