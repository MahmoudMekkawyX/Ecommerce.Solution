using ECommerce.Domain.Contracts.seeds;
using ECommerce.Domain.Models.products;
using ECommerce.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ECommerce.Persistence.Seeds
{
    public class DataSeeding(StoreDbContext context) : IDataSeeding
    {
        public async Task DataSeedAsync()
        {
            if ((await context.Database.GetPendingMigrationsAsync()).Any())
                await context.Database.MigrateAsync();

            // Seeding Product Brands
            if (!await context.productBrands.AnyAsync())
            {
                var productBrandData = await File.ReadAllTextAsync(@"..\Infrastructure\ECommerce.Persistence\Data\brands.json");
                var productBrands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandData);

                if (productBrands is not null && productBrands.Any())
                {
                    await context.productBrands.AddRangeAsync(productBrands);
                    await context.SaveChangesAsync();
                }
            }

            // Seeding Product Types
            if (!await context.productTypes.AnyAsync())
            {
                var productTypeData = await File.ReadAllTextAsync(@"..\Infrastructure\ECommerce.Persistence\Data\types.json");
                var productTypes = JsonSerializer.Deserialize<List<ProductType>>(productTypeData);

                if (productTypes is not null && productTypes.Any())
                {
                    await context.productTypes.AddRangeAsync(productTypes);
                    await context.SaveChangesAsync();
                }
            }

            // Seeding Products
            if (!await context.Products.AnyAsync())
            {
                var productData = await File.ReadAllTextAsync(@"..\Infrastructure\ECommerce.Persistence\Data\products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productData);

                if (products is not null && products.Any())
                {
                    await context.Products.AddRangeAsync(products);
                    await context.SaveChangesAsync();
                }
            }
        }

        
    }
}
