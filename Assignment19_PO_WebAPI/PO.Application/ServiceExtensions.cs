using Microsoft.Extensions.DependencyInjection;
using PO.Application.Services;

namespace PO.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection services)
    {
        services.AddScoped<CategoriesService>();
        services.AddScoped<CustomersService>();
        services.AddScoped<EmployeesService>();
        services.AddScoped<InvoicesService>();
        services.AddScoped<OrderDetailsService>();
        services.AddScoped<OrdersService>();
        services.AddScoped<ProductsService>();
        services.AddScoped<ShippersService>();
        services.AddScoped<SuppliersService>();
        return services;
    }
}
