using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Domain.Models.Ordering;
using ECommerce.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly StoreDbContext _context;

        public OrderRepository(StoreDbContext context) => _context = context;

        public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
            => await _context.Orders.AddAsync(order, cancellationToken);

        public async Task<IReadOnlyList<Order>> GetByBuyerAsync(string buyerEmail, CancellationToken cancellationToken = default)
            => await _context.Orders
                .AsNoTracking()
                .Include(order => order.Items)
                .Include(order => order.DeliveryMethod)
                .Where(order => order.BuyerEmail == buyerEmail)
                .OrderByDescending(order => order.OrderDate)
                .ToListAsync(cancellationToken);

        public async Task<Order?> GetByIdForBuyerAsync(int id, string buyerEmail, CancellationToken cancellationToken = default)
            => await _context.Orders
                .AsNoTracking()
                .Include(order => order.Items)
                .Include(order => order.DeliveryMethod)
                .FirstOrDefaultAsync(order => order.Id == id && order.BuyerEmail == buyerEmail, cancellationToken);

        public async Task<DeliveryMethod?> GetDeliveryMethodAsync(int id, CancellationToken cancellationToken = default)
            => await _context.DeliveryMethods.FindAsync(new object?[] { id }, cancellationToken);

        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync(CancellationToken cancellationToken = default)
            => await _context.DeliveryMethods
                .AsNoTracking()
                .OrderBy(method => method.Price)
                .ToListAsync(cancellationToken);
    }
}
