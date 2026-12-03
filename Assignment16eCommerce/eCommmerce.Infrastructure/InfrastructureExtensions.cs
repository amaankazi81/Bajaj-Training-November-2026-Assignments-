using eCommerce.Application.Contracts;
using eCommerce.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace eCommmerce.Infrastructure;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructureRegistrations(this IServiceCollection services)
    {
        services.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
        services.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        services.AddScoped<ICommonRepository<Cart>, CommonRepository<Cart>>();
        services.AddScoped<ICommonRepository<CartItem>, CommonRepository<CartItem>>();
        services.AddScoped<ICommonQueriesRepository, CommonQueriesRepository>();
        return services;
    }
}
