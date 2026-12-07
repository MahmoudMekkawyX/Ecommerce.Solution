using System.Linq;
using System.Threading.Tasks;
using ECommerce.Domain.Models.Ordering;
using ECommerce.Domain.Models.products;
using ECommerce.Persistence.Contexts;
using ECommerce.Services.Security;
using ECommerce.Domain.Models.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Persistence.Seed
{
    /// <summary>
    /// Fills an empty database with a small catalog, the delivery methods and one demo
    /// account so the API can be tried straight away. Safe to run on every start: it only
    /// writes when a table is empty.
    /// </summary>
    public static class StoreDbContextSeed
    {
        public const string DemoUserEmail = "demo@ecommerce.local";
        public const string DemoUserPassword = "Passw0rd!";

        public static async Task SeedAsync(StoreDbContext context)
        {
            await SeedDeliveryMethodsAsync(context);
            await SeedCatalogAsync(context);
            await SeedDemoUserAsync(context);
        }

        private static async Task SeedDeliveryMethodsAsync(StoreDbContext context)
        {
            if (await context.DeliveryMethods.AnyAsync())
            {
                return;
            }

            context.DeliveryMethods.AddRange(
                new DeliveryMethod
                {
                    ShortName = "Standard",
                    DeliveryTime = "3-5 days",
                    Description = "Courier delivery to your door",
                    Price = 30m
                },
                new DeliveryMethod
                {
                    ShortName = "Express",
                    DeliveryTime = "1-2 days",
                    Description = "Priority courier delivery",
                    Price = 70m
                });

            await context.SaveChangesAsync();
        }

        private static async Task SeedCatalogAsync(StoreDbContext context)
        {
            if (await context.Products.AnyAsync())
            {
                return;
            }

            var brands = new[]
            {
                new ProductBrand { Name = "Angular" },
                new ProductBrand { Name = "NetCore" },
                new ProductBrand { Name = "VS Code" },
                new ProductBrand { Name = "React" },
                new ProductBrand { Name = "Typescript" }
            };

            var types = new[]
            {
                new ProductType { Name = "Boards" },
                new ProductType { Name = "Hats" },
                new ProductType { Name = "Boots" },
                new ProductType { Name = "Gloves" }
            };

            context.productBrands.AddRange(brands);
            context.productTypes.AddRange(types);
            await context.SaveChangesAsync();

            var products = new[]
            {
                new Product
                {
                    Name = "Angular Speedster Board 2000",
                    Description = "Angular Speedster Board with the latest Angular logo",
                    PictureUrl = "https://picsum.photos/200",
                    Price = 200m,
                    BrandId = brands[0].Id,
                    TypeId = types[0].Id
                },
                new Product
                {
                    Name = "Green Angular Board 3000",
                    Description = "Green Angular Board 3000 with a grippy deck",
                    PictureUrl = "https://picsum.photos/201",
                    Price = 150m,
                    BrandId = brands[0].Id,
                    TypeId = types[0].Id
                },
                new Product
                {
                    Name = "Core Board Speed Rush 3",
                    Description = "Core Board Speed Rush 3 for the .NET crowd",
                    PictureUrl = "https://picsum.photos/202",
                    Price = 180m,
                    BrandId = brands[1].Id,
                    TypeId = types[0].Id
                },
                new Product
                {
                    Name = "Net Core Super Board",
                    Description = "Net Core Super Board with a durable deck",
                    PictureUrl = "https://picsum.photos/203",
                    Price = 300m,
                    BrandId = brands[1].Id,
                    TypeId = types[0].Id
                },
                new Product
                {
                    Name = "Blue Board 3000",
                    Description = "Blue Board 3000, an all rounder",
                    PictureUrl = "https://picsum.photos/204",
                    Price = 120m,
                    BrandId = brands[2].Id,
                    TypeId = types[0].Id
                },
                new Product
                {
                    Name = "React Speed Board",
                    Description = "React Speed Board with a light deck",
                    PictureUrl = "https://picsum.photos/205",
                    Price = 220m,
                    BrandId = brands[3].Id,
                    TypeId = types[0].Id
                },
                new Product
                {
                    Name = "Angular Black Cap",
                    Description = "Angular logo cap, one size",
                    PictureUrl = "https://picsum.photos/206",
                    Price = 25m,
                    BrandId = brands[0].Id,
                    TypeId = types[1].Id
                },
                new Product
                {
                    Name = "Net Core Black Cap",
                    Description = "Net Core logo cap, one size",
                    PictureUrl = "https://picsum.photos/207",
                    Price = 25m,
                    BrandId = brands[1].Id,
                    TypeId = types[1].Id
                },
                new Product
                {
                    Name = "TypeScript Boots",
                    Description = "TypeScript boots, reinforced toe",
                    PictureUrl = "https://picsum.photos/208",
                    Price = 90m,
                    BrandId = brands[4].Id,
                    TypeId = types[2].Id
                },
                new Product
                {
                    Name = "Angular Gloves",
                    Description = "Angular gloves, warm and grippy",
                    PictureUrl = "https://picsum.photos/209",
                    Price = 35m,
                    BrandId = brands[0].Id,
                    TypeId = types[3].Id
                }
            };

            context.Products.AddRange(products);
            await context.SaveChangesAsync();
        }

        private static async Task SeedDemoUserAsync(StoreDbContext context)
        {
            if (await context.Users.AnyAsync())
            {
                return;
            }

            var (hash, salt) = PasswordHasher.Hash(DemoUserPassword);

            context.Users.Add(new AppUser
            {
                DisplayName = "Demo User",
                Email = DemoUserEmail,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "Customer"
            });

            await context.SaveChangesAsync();
        }
    }
}
