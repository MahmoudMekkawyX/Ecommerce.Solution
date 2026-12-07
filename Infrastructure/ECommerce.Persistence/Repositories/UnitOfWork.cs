using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Persistence.Contexts;

namespace ECommerce.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StoreDbContext _context;

        public UnitOfWork(StoreDbContext context)
        {
            _context = context;
            Products = new ProductRepository(context);
            Brands = new BrandRepository(context);
            Types = new TypeRepository(context);
            Baskets = new BasketRepository(context);
            Orders = new OrderRepository(context);
            Users = new UserRepository(context);
        }

        public IProductRepository Products { get; }
        public IBrandRepository Brands { get; }
        public ITypeRepository Types { get; }
        public IBasketRepository Baskets { get; }
        public IOrderRepository Orders { get; }
        public IUserRepository Users { get; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => _context.SaveChangesAsync(cancellationToken);
    }
}
