using System.Threading;
using System.Threading.Tasks;
using ECommerce.Abstruction.Repositories;
using ECommerce.Domain.Models.Identity;
using ECommerce.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly StoreDbContext _context;

        public UserRepository(StoreDbContext context) => _context = context;

        public async Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
            => await _context.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

        public async Task<AppUser?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => await _context.Users.FindAsync(new object?[] { id }, cancellationToken);

        public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
            => await _context.Users.AnyAsync(user => user.Email == email, cancellationToken);

        public async Task AddAsync(AppUser user, CancellationToken cancellationToken = default)
            => await _context.Users.AddAsync(user, cancellationToken);
    }
}
