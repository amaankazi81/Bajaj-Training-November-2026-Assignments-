using Microsoft.Extensions.DependencyInjection;
using PO.Application.Contracts;
using PO.Entities;

namespace PO.Repository;

public static class RepositoryExtentions
{
    public static IServiceCollection AddRepositoryRegistrations(this IServiceCollection collection)
    {
        collection.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        collection.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        collection.AddScoped<ICommonRepository<Employee>, CommonRepository<Employee>>();
        collection.AddScoped<ICommonRepository<Invoice>, CommonRepository<Invoice>>();
        collection.AddScoped<ICommonRepository<Order>, CommonRepository<Order>>();
        collection.AddScoped<ICommonRepository<OrderDetail>, CommonRepository<OrderDetail>>();
        collection.AddScoped<ICommonRepository<Product>, CommonRepository<Product>>();
        collection.AddScoped<ICommonRepository<Shipper>, CommonRepository<Shipper>>();
        collection.AddScoped<ICommonRepository<Supplier>, CommonRepository<Supplier>>();
        return collection;
    }
}
