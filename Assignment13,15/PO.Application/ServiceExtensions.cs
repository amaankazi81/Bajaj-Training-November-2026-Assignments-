using Microsoft.Extensions.DependencyInjection;
using PO.Application.Services;
using System.ComponentModel.Design;

namespace PO.Application;

public static class ServiceExtenstions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<CustomerService>();
        collection.AddScoped<CategoryService>();
        collection.AddScoped<EmployeeService>();
        collection.AddScoped<InvoiceService>();
        collection.AddScoped<OrderService>();
        collection.AddScoped<OrderDetailService>();
        collection.AddScoped<ProductService>();
        collection.AddScoped<ShipperService>();
        collection.AddScoped<SupplierService>();
        return collection;
    }
}
