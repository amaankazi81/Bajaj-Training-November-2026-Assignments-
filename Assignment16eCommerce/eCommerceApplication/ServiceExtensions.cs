using eCommerce.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ProductsService>();
        services.AddScoped<CategoriesService>();
        services.AddScoped<CartsService>();
        services.AddScoped<CartItemsService>();
        services.AddScoped<CommonQueriesServices>();
        return services;
    }
}
