using eCommerce.ProductService.DataAccessLayer.Context;
using eCommerce.ProductService.DataAccessLayer.Repositories;
using eCommerce.ProductService.DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.ProductsService.DataAccessLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection services,
                                    IConfiguration configuration)
        {
            // Register your data access services here
            // For example:
            // services.AddScoped<IYourRepository, YourRepository>();
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseMySQL(configuration.GetConnectionString("DefaultConnection")!);
            });
            services.AddScoped<IProductRepository, ProductsRepository>();
            return services;
        }
    }
}
