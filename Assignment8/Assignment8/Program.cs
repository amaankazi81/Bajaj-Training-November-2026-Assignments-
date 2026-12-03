using System.Xml.Linq;

namespace Assignment8;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Assignment 8!");

        var customerOrders = GetAllCustomers()
            .Join(
                GetAllOrders(),
                customer => customer.CustomerId,
                order => order.CustomerId,
                (customer, order) => new
                {
                    customer,
                    order
                }
            )
            .Join(
                GetAllOrderItems(),
                x => x.order.OrderId,
                orderItem => orderItem.OrderId,
                (x, orderItem) => new
                {
                    x.customer,
                    x.order,
                    orderItem
                }
            )
            .Join(
                GetAllProducts(),
                x => x.orderItem.ProductId,
                product => product.ProductId,
                (x, product) => new
                {
                    CustomerName = x.customer.ContactName,
                    ShipCity = x.customer.City,
                    OrderDate = x.order.OrderDate,
                    ShipDate = x.order.RequiredDate,
                    ProductName = product.ProductName,
                    ActualPrice = product.Price,
                    SellingPrice = product.Price -
                        (product.Price * product.Discount / 100),
                    PayablePrice = product.Price -
                        (product.Price * product.Discount / 100)
                        * x.orderItem.Quantity
                }
            );


        foreach (var co in customerOrders)
        {
            Console.WriteLine($"Customer {co.CustomerName} has placed the order on {co.OrderDate} which needs to be shipped on {co.ShipDate} to {co.ShipCity}!" +
                $"Product Name is {co.ProductName} with Actual Price of {co.ActualPrice} and Selling Price of {co.SellingPrice} and Payable Amount of {co.PayablePrice}");
            Console.WriteLine();
        }

    }

    private static List<Customer> GetAllCustomers()
    {
        return new List<Customer>()
        {
            new Customer() { CustomerId = 1, ContactName = "John Doe", City = "New York" },
            new Customer() { CustomerId = 2, ContactName = "Jane Smith", City = "Los Angeles" },
            new Customer() { CustomerId = 3, ContactName = "Michael Johnson", City = "Chicago" },
            new Customer() { CustomerId = 4, ContactName = "Emily Davis", City = "Houston" },
            new Customer() { CustomerId = 5, ContactName = "William Brown", City = "New York" },
            new Customer() { CustomerId = 6, ContactName = "Olivia Wilson", City = "Chicago" },
        };
    }

    private static List<Order> GetAllOrders()
    {
        return new List<Order>() {
        new Order() {OrderId = 101, OrderDate = DateTime.Now, RequiredDate = DateTime.Now.AddDays(3), CustomerId = 1},
        new Order() {OrderId = 102, OrderDate = DateTime.Now, RequiredDate = DateTime.Now.AddDays(3), CustomerId = 1},
        new Order() {OrderId = 103, OrderDate = DateTime.Now, RequiredDate = DateTime.Now.AddDays(5), CustomerId = 2},
        new Order() {OrderId = 104, OrderDate = DateTime.Now, RequiredDate = DateTime.Now.AddDays(9), CustomerId = 3},
        new Order() {OrderId = 105, OrderDate = DateTime.Now, RequiredDate = DateTime.Now.AddDays(6), CustomerId = 4},
        new Order() {OrderId = 106, OrderDate = DateTime.Now, RequiredDate = DateTime.Now.AddDays(4), CustomerId = 5}
        };
    }

    private static List<Product> GetAllProducts()
    {
        var products = from xmlProducts in XElement.Load(@"D:\Amaan\Bajaj Training\Assignments\Assignment8\Assignment8\Products.xml").Elements()
                       select new Product
                       {
                           ProductId = Convert.ToInt32(xmlProducts.Attribute("ProductId").Value),
                           ProductName = xmlProducts.Attribute("ProductName").Value,
                           Price = Convert.ToDouble(xmlProducts.Attribute("Price").Value),
                           Discount = Convert.ToInt32(xmlProducts.Attribute("Discount").Value)
                       };
        return products.ToList();
    }

    private static List<OrderItem> GetAllOrderItems()
    {
        return new List<OrderItem>() {
            new OrderItem(){ItemId = 1, Quantity = 2, ProductId = 1001, OrderId = 101 },
            new OrderItem(){ItemId = 2, Quantity = 1, ProductId = 1002, OrderId = 102 },
            new OrderItem(){ItemId = 3, Quantity = 4, ProductId = 1003, OrderId = 103 },
            new OrderItem(){ItemId = 4, Quantity = 1, ProductId = 1004, OrderId = 104 },
            new OrderItem(){ItemId = 5, Quantity = 1, ProductId = 1005, OrderId = 105 },
            new OrderItem(){ItemId = 6, Quantity = 2, ProductId = 1005, OrderId = 106 },
        };
    }
}
