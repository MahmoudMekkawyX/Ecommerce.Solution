using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Domain.Models.Basket;
using ECommerce.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories
{
    public class BasketRepository : IBasketRepository
    {
        private readonly StoreDbContext _context;

        public BasketRepository(StoreDbContext context) => _context = context;

        public async Task<CustomerBasket?> GetAsync(string id, CancellationToken cancellationToken = default)
            => await _context.Baskets
                .Include(basket => basket.Items)
                .FirstOrDefaultAsync(basket => basket.Id == id, cancellationToken);

        public async Task<CustomerBasket> AddOrUpdateAsync(CustomerBasket basket, CancellationToken cancellationToken = default)
        {
            var existing = await _context.Baskets
                .Include(b => b.Items)
                .FirstOrDefaultAsync(b => b.Id == basket.Id, cancellationToken);

            if (existing is null)
            {
                await _context.Baskets.AddAsync(basket, cancellationToken);
                return basket;
            }

            // The basket the client sent replaces the items it held before.
            _context.BasketItems.RemoveRange(existing.Items);
            existing.Items.Clear();

            foreach (var item in basket.Items)
            {
                item.CustomerBasketId = existing.Id;
                existing.Items.Add(item);
            }

            return existing;
        }

        public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
        {
            var basket = await _context.Baskets
                .Include(b => b.Items)
                .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

            if (basket is null)
            {
                return false;
            }

            _context.Baskets.Remove(basket);
            return true;
        }
    }
}
