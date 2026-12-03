using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PO.Application;
using PO.Application.Services;
using PO.DAL;
using PO.Entities;
using PO.Repository;

var connectionString = Environment.GetEnvironmentVariable("PO_DB_CONNECTION_STRING")
    ?? "Server=(localdb)\\MSSQLLocalDB;Database=EfCoreAssignment13;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

var services = new ServiceCollection();
services.AddDbContext<PoDbContext>(options => options.UseSqlServer(connectionString));
services.AddRepositoryRegistrations();
services.AddServiceRegistrations();

using var serviceProvider = services.BuildServiceProvider();
using var scope = serviceProvider.CreateScope();
var provider = scope.ServiceProvider;

await RunAsync(provider);

static async Task RunAsync(IServiceProvider provider)
{
    while (true)
    {
        Console.WriteLine("\nChoose an entity:");
        Console.WriteLine("1. Categories  2. Customers  3. Employees");
        Console.WriteLine("4. Invoices    5. Orders     6. Order details");
        Console.WriteLine("7. Products    8. Shippers   9. Suppliers");
        Console.WriteLine("0. Exit");
        Console.Write("Select an option: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1": await ManageCategoriesAsync(provider); break;
            case "2": await ManageCustomersAsync(provider); break;
            case "3": await ManageEmployeesAsync(provider); break;
            case "4": await ManageInvoicesAsync(provider); break;
            case "5": await ManageOrdersAsync(provider); break;
            case "6": await ManageOrderDetailsAsync(provider); break;
            case "7": await ManageProductsAsync(provider); break;
            case "8": await ManageShippersAsync(provider); break;
            case "9": await ManageSuppliersAsync(provider); break;
            case "0": return;
            default: Console.WriteLine("Invalid option. Enter a number from 0 to 9."); break;
        }
    }
}

static Task ManageCategoriesAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<CategoryService>();
    return ManageEntityAsync("Category", service.GetAllCategoryAsync, service.GetCategoryDetailsAsync,
        CreateCategory, EditCategory, service.RegisterCategory, service.ModifyCategory, service.DeleteCategory,
        x => $"ID: {x.CategoryId} | Name: {x.CategoryName} | Description: {x.Description ?? "-"} | Created: {x.CreatedOn:g}");
}

static Task ManageCustomersAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<CustomerService>();
    return ManageEntityAsync("Customer", service.GetAllCustomerAsync, service.GetCustomerDetailsAsync,
        CreateCustomer, EditCustomer, service.RegisterCustomer, service.ModifyCustomer, service.DeleteCustomer,
        x => $"ID: {x.CustomerId} | Name: {x.FullName} | Contact: {x.ContactName} | Email: {x.Email ?? "-"} | Phone: {x.Phone ?? "-"} | City: {x.City}");
}

static Task ManageEmployeesAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<EmployeeService>();
    return ManageEntityAsync("Employee", service.GetAllEmployeeAsync, service.GetEmployeeDetailsAsync,
        CreateEmployee, EditEmployee, service.RegisterEmployee, service.ModifyEmployee, service.DeleteEmployee,
        x => $"ID: {x.EmployeeId} | Name: {x.FullName} | Role: {x.Role ?? "-"} | Email: {x.Email ?? "-"} | Created: {x.CreatedOn:g}");
}

static Task ManageInvoicesAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<InvoiceService>();
    return ManageEntityAsync("Invoice", service.GetAllInvoiceAsync, service.GetInvoiceDetailsAsync,
        CreateInvoice, EditInvoice, service.RegisterInvoice, service.ModifyInvoice, service.DeleteInvoice,
        x => $"ID: {x.InvoiceId} | Date: {x.InvoiceDate:d} | Total: {x.TotalAmount:C} | Paid: {x.IsPaid} | Order ID: {x.OrderId}");
}

static Task ManageOrdersAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<OrderService>();
    return ManageEntityAsync("Order", service.GetAllOrderAsync, service.GetOrderDetailsAsync,
        CreateOrder, EditOrder, service.RegisterOrder, service.ModifyOrder, service.DeleteOrder,
        x => $"ID: {x.OrderId} | Date: {x.OrderDate:d} | Shipped: {x.ShippedDate?.ToString("d") ?? "Not shipped"} | Customer ID: {x.CustomerId} | Employee ID: {x.EmployeeId} | Shipper ID: {x.ShipperId}");
}

static Task ManageOrderDetailsAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<OrderDetailService>();
    return ManageEntityAsync("Order detail", service.GetAllOrderDetailAsync, service.GetOrderDetailDetailsAsync,
        CreateOrderDetail, EditOrderDetail, service.RegisterOrderDetail, service.ModifyOrderDetail, service.DeleteOrderDetail,
        x => $"ID: {x.OrderDetailId} | Order ID: {x.OrderId} | Product ID: {x.ProductId} | Quantity: {x.Quantity} | Unit price: {x.UnitPrice:C}");
}

static Task ManageProductsAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<ProductService>();
    return ManageEntityAsync("Product", service.GetAllProductAsync, service.GetProductDetailsAsync,
        CreateProduct, EditProduct, service.RegisterProduct, service.ModifyProduct, service.DeleteProduct,
        x => $"ID: {x.ProductId} | Name: {x.ProductName} | Price: {x.UnitPrice:C} | Stock: {x.UnitsInStock} | Category ID: {x.CategoryId} | Supplier ID: {x.SupplierId}");
}

static Task ManageShippersAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<ShipperService>();
    return ManageEntityAsync("Shipper", service.GetAllShipperAsync, service.GetShipperDetailsAsync,
        CreateShipper, EditShipper, service.RegisterShipper, service.ModifyShipper, service.DeleteShipper,
        x => $"ID: {x.ShipperId} | Company: {x.CompanyName} | Phone: {x.Phone ?? "-"}");
}

static Task ManageSuppliersAsync(IServiceProvider provider)
{
    var service = provider.GetRequiredService<SupplierService>();
    return ManageEntityAsync("Supplier", service.GetAllSupplierAsync, service.GetSupplierDetailsAsync,
        CreateSupplier, EditSupplier, service.RegisterSupplier, service.ModifySupplier, service.DeleteSupplier,
        x => $"ID: {x.SupplierId} | Company: {x.CompanyName} | Contact: {x.ContactName ?? "-"} | Phone: {x.Phone ?? "-"}");
}

static async Task ManageEntityAsync<T>(string name, Func<Task<List<T>>> getAll, Func<int, Task<T>> getById,
    Func<T> create, Action<T> edit, Func<T, Task<int>> insert, Func<T, Task<int>> update,
    Func<T, Task<int>> delete, Func<T, string> format) where T : class
{
    while (true)
    {
        Console.WriteLine($"\n{name} management");
        Console.WriteLine("1. List  2. Search by ID  3. Add  4. Update  5. Delete  0. Back");
        Console.Write("Select an option: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                var items = await getAll();
                if (items.Count == 0) Console.WriteLine($"No {name.ToLowerInvariant()} records found.");
                foreach (var item in items) Console.WriteLine(format(item));
                break;
            case "2":
                await FindAsync(name, getById, format);
                break;
            case "3":
                var newItem = create();
                var inserted = await insert(newItem);
                Console.WriteLine(inserted > 0 ? $"{name} added." : $"{name} was not added.");
                break;
            case "4":
                await UpdateAsync(name, getById, edit, update, format);
                break;
            case "5":
                await DeleteAsync(name, getById, delete, format);
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Invalid option. Enter a number from 0 to 5.");
                break;
        }
    }
}

static async Task FindAsync<T>(string name, Func<int, Task<T>> getById, Func<T, string> format) where T : class
{
    var id = ReadId($"{name} ID");
    if (id is null) return;
    var item = await getById(id.Value);
    Console.WriteLine(item is null ? $"No {name.ToLowerInvariant()} found with ID {id}." : format(item));
}

static async Task UpdateAsync<T>(string name, Func<int, Task<T>> getById, Action<T> edit,
    Func<T, Task<int>> update, Func<T, string> format) where T : class
{
    var id = ReadId($"{name} ID");
    if (id is null) return;
    var item = await getById(id.Value);
    if (item is null)
    {
        Console.WriteLine($"No {name.ToLowerInvariant()} found with ID {id}.");
        return;
    }

    Console.WriteLine(format(item));
    Console.WriteLine("Press Enter to keep the current value.");
    edit(item);
    var result = await update(item);
    Console.WriteLine(result > 0 ? $"{name} updated." : "No changes were saved.");
}

static async Task DeleteAsync<T>(string name, Func<int, Task<T>> getById,
    Func<T, Task<int>> delete, Func<T, string> format) where T : class
{
    var id = ReadId($"{name} ID");
    if (id is null) return;
    var item = await getById(id.Value);
    if (item is null)
    {
        Console.WriteLine($"No {name.ToLowerInvariant()} found with ID {id}.");
        return;
    }

    Console.WriteLine(format(item));
    Console.Write("Delete this record? (y/N): ");
    if (!string.Equals(Console.ReadLine()?.Trim(), "y", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Delete cancelled.");
        return;
    }

    var result = await delete(item);
    Console.WriteLine(result > 0 ? $"{name} deleted." : $"{name} was not deleted.");
}

static Category CreateCategory() => new()
{
    CategoryName = ReadRequired("Category name"),
    Description = ReadOptional("Description"),
    CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditCategory(Category x) { x.CategoryName = ReadRequired("Category name", x.CategoryName); x.Description = ReadOptional("Description", x.Description); }

static Customer CreateCustomer() => new()
{
    FullName = ReadRequired("Full name"), ContactName = ReadRequired("Contact name"),
    Address = ReadRequired("Address"), City = ReadRequired("City"), Email = ReadOptional("Email"),
    Phone = ReadOptional("Phone"), CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditCustomer(Customer x) { x.FullName = ReadRequired("Full name", x.FullName); x.ContactName = ReadRequired("Contact name", x.ContactName); x.Address = ReadRequired("Address", x.Address); x.City = ReadRequired("City", x.City); x.Email = ReadOptional("Email", x.Email); x.Phone = ReadOptional("Phone", x.Phone); }

static Employee CreateEmployee() => new()
{
    FullName = ReadRequired("Full name"), Role = ReadOptional("Role"), Email = ReadOptional("Email"),
    CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditEmployee(Employee x) { x.FullName = ReadRequired("Full name", x.FullName); x.Role = ReadOptional("Role", x.Role); x.Email = ReadOptional("Email", x.Email); }

static Invoice CreateInvoice() => new()
{
    InvoiceDate = ReadDate("Invoice date", DateTime.Today), TotalAmount = ReadDecimal("Total amount"),
    IsPaid = ReadBoolean("Is paid"), OrderId = ReadId("Order ID") ?? 0,
    CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditInvoice(Invoice x) { x.InvoiceDate = ReadDate("Invoice date", x.InvoiceDate); x.TotalAmount = ReadDecimal("Total amount", x.TotalAmount); x.IsPaid = ReadBoolean("Is paid", x.IsPaid); x.OrderId = ReadId("Order ID", x.OrderId) ?? x.OrderId; }

static Order CreateOrder() => new()
{
    OrderDate = ReadDate("Order date", DateTime.Today), ShippedDate = ReadOptionalDate("Shipped date"),
    CustomerId = ReadId("Customer ID") ?? 0, EmployeeId = ReadId("Employee ID") ?? 0, ShipperId = ReadId("Shipper ID") ?? 0,
    CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditOrder(Order x) { x.OrderDate = ReadDate("Order date", x.OrderDate); x.ShippedDate = ReadOptionalDate("Shipped date", x.ShippedDate); x.CustomerId = ReadId("Customer ID", x.CustomerId) ?? x.CustomerId; x.EmployeeId = ReadId("Employee ID", x.EmployeeId) ?? x.EmployeeId; x.ShipperId = ReadId("Shipper ID", x.ShipperId) ?? x.ShipperId; }

static OrderDetail CreateOrderDetail() => new()
{
    OrderId = ReadId("Order ID") ?? 0, ProductId = ReadId("Product ID") ?? 0,
    Quantity = ReadPositiveInt("Quantity"), UnitPrice = ReadDecimal("Unit price"),
    CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditOrderDetail(OrderDetail x) { x.OrderId = ReadId("Order ID", x.OrderId) ?? x.OrderId; x.ProductId = ReadId("Product ID", x.ProductId) ?? x.ProductId; x.Quantity = ReadPositiveInt("Quantity", x.Quantity); x.UnitPrice = ReadDecimal("Unit price", x.UnitPrice); }

static Product CreateProduct() => new()
{
    ProductName = ReadRequired("Product name"), UnitPrice = ReadDecimal("Unit price"), UnitsInStock = ReadNonNegativeInt("Units in stock"),
    CategoryId = ReadId("Category ID") ?? 0, SupplierId = ReadId("Supplier ID") ?? 0,
    CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditProduct(Product x) { x.ProductName = ReadRequired("Product name", x.ProductName); x.UnitPrice = ReadDecimal("Unit price", x.UnitPrice); x.UnitsInStock = ReadNonNegativeInt("Units in stock", x.UnitsInStock); x.CategoryId = ReadId("Category ID", x.CategoryId) ?? x.CategoryId; x.SupplierId = ReadId("Supplier ID", x.SupplierId) ?? x.SupplierId; }

static Shipper CreateShipper() => new()
{
    CompanyName = ReadRequired("Company name"), Phone = ReadOptional("Phone"), CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditShipper(Shipper x) { x.CompanyName = ReadRequired("Company name", x.CompanyName); x.Phone = ReadOptional("Phone", x.Phone); }

static Supplier CreateSupplier() => new()
{
    CompanyName = ReadRequired("Company name"), ContactName = ReadOptional("Contact name"), Phone = ReadOptional("Phone"),
    CreatedBy = ReadCreatedBy(), CreatedOn = DateTime.UtcNow
};
static void EditSupplier(Supplier x) { x.CompanyName = ReadRequired("Company name", x.CompanyName); x.ContactName = ReadOptional("Contact name", x.ContactName); x.Phone = ReadOptional("Phone", x.Phone); }

static string ReadCreatedBy() => ReadOptional("Created by") ?? "ConsoleApp";

static int? ReadId(string label, int? currentValue = null)
{
    while (true)
    {
        Console.Write($"{label}{(currentValue is null ? string.Empty : $" [{currentValue}]")}: ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input) && currentValue.HasValue) return currentValue;
        if (int.TryParse(input, out var value) && value > 0) return value;
        Console.WriteLine("Enter a valid positive ID.");
    }
}

static int ReadPositiveInt(string label, int? currentValue = null)
{
    while (true)
    {
        Console.Write($"{label}{(currentValue is null ? string.Empty : $" [{currentValue}]")}: ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input) && currentValue.HasValue) return currentValue.Value;
        if (int.TryParse(input, out var value) && value > 0) return value;
        Console.WriteLine("Enter a positive whole number.");
    }
}

static int ReadNonNegativeInt(string label, int? currentValue = null)
{
    while (true)
    {
        Console.Write($"{label}{(currentValue is null ? string.Empty : $" [{currentValue}]")}: ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input) && currentValue.HasValue) return currentValue.Value;
        if (int.TryParse(input, out var value) && value >= 0) return value;
        Console.WriteLine("Enter zero or a positive whole number.");
    }
}

static decimal ReadDecimal(string label, decimal? currentValue = null)
{
    while (true)
    {
        Console.Write($"{label}{(currentValue is null ? string.Empty : $" [{currentValue}]")}: ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input) && currentValue.HasValue) return currentValue.Value;
        if (decimal.TryParse(input, out var value) && value >= 0) return value;
        Console.WriteLine("Enter a valid non-negative amount.");
    }
}

static bool ReadBoolean(string label, bool? currentValue = null)
{
    while (true)
    {
        Console.Write($"{label} (y/n){(currentValue is null ? string.Empty : $" [{(currentValue.Value ? "y" : "n")}]")}: ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input) && currentValue.HasValue) return currentValue.Value;
        if (string.Equals(input, "y", StringComparison.OrdinalIgnoreCase)) return true;
        if (string.Equals(input, "n", StringComparison.OrdinalIgnoreCase)) return false;
        Console.WriteLine("Enter y or n.");
    }
}

static DateTime ReadDate(string label, DateTime? currentValue = null)
{
    while (true)
    {
        Console.Write($"{label} (yyyy-MM-dd){(currentValue is null ? string.Empty : $" [{currentValue:yyyy-MM-dd}]")}: ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(input) && currentValue.HasValue) return currentValue.Value;
        if (DateTime.TryParse(input, out var value)) return value;
        Console.WriteLine("Enter a valid date.");
    }
}

static DateTime? ReadOptionalDate(string label, DateTime? currentValue = null)
{
    Console.Write($"{label} (yyyy-MM-dd, blank for none){(currentValue is null ? string.Empty : $" [{currentValue:yyyy-MM-dd}]")}: ");
    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(input)) return currentValue;
    if (DateTime.TryParse(input, out var value)) return value;
    Console.WriteLine("Invalid date; leaving it unchanged.");
    return currentValue;
}

static string ReadRequired(string label, string? currentValue = null)
{
    while (true)
    {
        Console.Write($"{label}{(currentValue is null ? string.Empty : $" [{currentValue}]")}: ");
        var value = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(value) && currentValue is not null) return currentValue;
        if (!string.IsNullOrWhiteSpace(value)) return value;
        Console.WriteLine($"{label} is required.");
    }
}

static string? ReadOptional(string label, string? currentValue = null)
{
    Console.Write($"{label}{(currentValue is null ? string.Empty : $" [{currentValue}]")}: ");
    var value = Console.ReadLine()?.Trim();
    return string.IsNullOrEmpty(value) ? currentValue : value;
}
