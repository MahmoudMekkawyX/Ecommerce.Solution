using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Domain.Models.products;
using ECommerce.Persistence.Contexts;
using ECommerce.Shared.Common;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories
{
    public class ProductRepository : GenericRepository<Product, int>, IProductRepository
    {
        public ProductRepository(StoreDbContext context) : base(context)
        {
        }

        public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(
            ProductQueryParameters parameters, CancellationToken cancellationToken = default)
        {
            var query = Set.AsNoTracking()
                .Include(product => product.Brand)
                .Include(product => product.Type)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(parameters.Search))
            {
                var term = parameters.Search.Trim();
                query = query.Where(product =>
                    product.Name.Contains(term) || product.Description.Contains(term));
            }

            if (parameters.BrandId.HasValue)
            {
                query = query.Where(product => product.BrandId == parameters.BrandId.Value);
            }

            if (parameters.TypeId.HasValue)
            {
                query = query.Where(product => product.TypeId == parameters.TypeId.Value);
            }

            query = parameters.Sort switch
            {
                "priceAsc" => query.OrderBy(product => product.Price),
                "priceDesc" => query.OrderByDescending(product => product.Price),
                "nameAsc" => query.OrderBy(product => product.Name),
                "nameDesc" => query.OrderByDescending(product => product.Name),
                "newest" => query.OrderByDescending(product => product.Id),
                _ => query.OrderBy(product => product.Id)
            };

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((parameters.PageIndex - 1) * parameters.PageSize)
                .Take(parameters.PageSize)
                .ToListAsync(cancellationToken);

            return (items, totalCount);
        }

        public async Task<Product?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default)
            => await Set.AsNoTracking()
                .Include(product => product.Brand)
                .Include(product => product.Type)
                .FirstOrDefaultAsync(product => product.Id == id, cancellationToken);

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            var normalized = name.Trim().ToLower();
            return await Set.AnyAsync(
                product => product.Name.ToLower() == normalized && (!excludeId.HasValue || product.Id != excludeId.Value),
                cancellationToken);
        }

        public async Task<bool> AnyWithBrandAsync(int brandId, CancellationToken cancellationToken = default)
            => await Set.AnyAsync(product => product.BrandId == brandId, cancellationToken);

        public async Task<bool> AnyWithTypeAsync(int typeId, CancellationToken cancellationToken = default)
            => await Set.AnyAsync(product => product.TypeId == typeId, cancellationToken);
    }

    public class BrandRepository : GenericRepository<ProductBrand, int>, IBrandRepository
    {
        public BrandRepository(StoreDbContext context) : base(context)
        {
        }

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            var normalized = name.Trim().ToLower();
            return await Set.AnyAsync(
                brand => brand.Name.ToLower() == normalized && (!excludeId.HasValue || brand.Id != excludeId.Value),
                cancellationToken);
        }

        public override async Task<IReadOnlyList<ProductBrand>> GetAllAsync(CancellationToken cancellationToken = default)
            => await Set.AsNoTracking().OrderBy(brand => brand.Name).ToListAsync(cancellationToken);
    }

    public class TypeRepository : GenericRepository<ProductType, int>, ITypeRepository
    {
        public TypeRepository(StoreDbContext context) : base(context)
        {
        }

        public async Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
        {
            var normalized = name.Trim().ToLower();
            return await Set.AnyAsync(
                type => type.Name.ToLower() == normalized && (!excludeId.HasValue || type.Id != excludeId.Value),
                cancellationToken);
        }

        public override async Task<IReadOnlyList<ProductType>> GetAllAsync(CancellationToken cancellationToken = default)
            => await Set.AsNoTracking().OrderBy(type => type.Name).ToListAsync(cancellationToken);
    }
}
