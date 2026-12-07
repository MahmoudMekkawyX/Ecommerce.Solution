using System.Text;
using ECommerce.Persistence.Contexts;
using ECommerce.Persistence.Extensions;
using ECommerce.Persistence.Seed;
using ECommerce.Presentation.Middleware;
using ECommerce.Services.Extensions;
using ECommerce.Shared.Common;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Ecommerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Controllers live in the presentation class library, so its assembly has to be
            // registered explicitly. Validation failures answer with the same error shape
            // as everything else.
            builder.Services
                .AddControllers()
                .AddApplicationPart(typeof(ECommerce.Presentation.Controllers.ProductsController).Assembly)
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(entry => entry.Value?.Errors.Count > 0)
                            .SelectMany(entry => entry.Value!.Errors.Select(error => new ApiError
                            {
                                Field = entry.Key,
                                Message = string.IsNullOrWhiteSpace(error.ErrorMessage)
                                    ? "The value is not valid."
                                    : error.ErrorMessage
                            }))
                            .ToList();

                        var body = new ApiErrorResponse
                        {
                            StatusCode = StatusCodes.Status400BadRequest,
                            Message = "One or more fields are not valid.",
                            Errors = errors
                        };

                        return new BadRequestObjectResult(body);
                    };
                });

            builder.Services.AddOpenApi();

            // SQL Server by default. Set Database:UseInMemory to true to run the API with no
            // database server at all - handy for a quick look or a demo.
            var useInMemory = builder.Configuration.GetValue<bool>("Database:UseInMemory");
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                if (useInMemory)
                {
                    options.UseInMemoryDatabase("EcommerceApi");
                }
                else
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                }
            });

            builder.Services.AddPersistenceServices();
            builder.Services.AddApplicationServices();

            var jwtKey = builder.Configuration["Jwt:Key"]
                         ?? throw new InvalidOperationException("Jwt:Key is missing from configuration.");

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
                        ClockSkew = TimeSpan.FromMinutes(1)
                    };
                });

            builder.Services.AddAuthorization();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("Default", policy => policy
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowAnyOrigin());
            });

            var app = builder.Build();

            app.UseMiddleware<ExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseCors("Default");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            await ApplyDatabaseSetupAsync(app, useInMemory);

            await app.RunAsync();
        }

        /// <summary>
        /// Applies migrations (or creates the in-memory store) and seeds the catalog.
        /// A database that is not reachable is logged and the API still starts, so the
        /// catalog endpoints can be exercised without SQL Server running.
        /// </summary>
        private static async Task ApplyDatabaseSetupAsync(WebApplication app, bool useInMemory)
        {
            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            try
            {
                var context = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

                if (useInMemory)
                {
                    await context.Database.EnsureCreatedAsync();
                }
                else if (app.Environment.IsDevelopment())
                {
                    await context.Database.MigrateAsync();
                }

                await StoreDbContextSeed.SeedAsync(context);
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception,
                    "Database setup was skipped: {Message}. The API started without a database connection.",
                    exception.Message);
            }
        }
    }
}
