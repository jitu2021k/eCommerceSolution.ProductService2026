using eCommerce.ProductService.BusinessLogicLayer.Mappers;
using eCommerce.ProductService.BusinessLogicLayer.ServiceContracts;
using eCommerce.ProductService.BusinessLogicLayer.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
namespace eCommerce.ProductsService.BusinessLogicLayer
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessAccessLayer(this IServiceCollection services)
        {
            // Register your data access services here
            // For example:
            // services.AddScoped<I9YourRepository, YourRepository>();
            services.AddAutoMapper(typeof(ProductAddRequestToProductMappingProfile).Assembly);
            services.AddValidatorsFromAssemblyContaining<ProductAddRequestValidator>();
            services.AddScoped<IProductsService, eCommerce.ProductService.BusinessLogicLayer.Services.ProductService>();
            return services;
        }
    }
}
