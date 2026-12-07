using ECommerce.Abstruction.Repositories;
using ECommerce.Persistence.Contexts;
using ECommerce.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Persistence.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>Registers the persistence layer against a context already configured by the host.</summary>
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;
        }

        /// <summary>Convenience overload that also configures the SQL Server context.</summary>
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<StoreDbContext>(options => options.UseSqlServer(connectionString));
            return services.AddPersistenceServices();
        }
    }
}
