using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories
{
    /// <summary>Thin EF Core wrapper. Nothing is saved here; the unit of work owns the commit.</summary>
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : class
    {
        protected readonly StoreDbContext Context;
        protected readonly DbSet<TEntity> Set;

        public GenericRepository(StoreDbContext context)
        {
            Context = context;
            Set = context.Set<TEntity>();
        }

        public virtual async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            => await Set.AsNoTracking().ToListAsync(cancellationToken);

        public virtual async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
            => await Set.FindAsync(new object?[] { id }, cancellationToken);

        public virtual async Task<bool> ExistsAsync(TKey id, CancellationToken cancellationToken = default)
            => await GetByIdAsync(id, cancellationToken) is not null;

        public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
            => await Set.AddAsync(entity, cancellationToken);

        public virtual void Update(TEntity entity) => Set.Update(entity);

        public virtual void Delete(TEntity entity) => Set.Remove(entity);
    }
}
