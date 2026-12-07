using ECommerce.Abstruction.Services;
using ECommerce.Services.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.Services.Extensions
{
    public static class ServiceCollectionExtensions
    {
        /// <summary>Registers the application services. The unit of work itself is registered by the persistence layer.</summary>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBrandService, BrandService>();
            services.AddScoped<ITypeService, TypeService>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();
            return services;
        }
    }
}
