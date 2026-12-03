USE [EfCoreAssignment13];
GO

SET NOCOUNT ON;
BEGIN TRANSACTION;

-- Categories
SET IDENTITY_INSERT dbo.Categories ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryId = 1)
	INSERT dbo.Categories (CategoryId, CategoryName, Description, CreatedBy, CreatedOn)
	VALUES (1, 'Electronics', 'Phones, computers and accessories', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryId = 2)
	INSERT dbo.Categories (CategoryId, CategoryName, Description, CreatedBy, CreatedOn)
	VALUES (2, 'Clothing', 'Men, women and children clothing', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryId = 3)
	INSERT dbo.Categories (CategoryId, CategoryName, Description, CreatedBy, CreatedOn)
	VALUES (3, 'Home & Kitchen', 'Household and kitchen items', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryId = 4)
	INSERT dbo.Categories (CategoryId, CategoryName, Description, CreatedBy, CreatedOn)
	VALUES (4, 'Books', 'Fiction and educational books', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Categories WHERE CategoryId = 5)
	INSERT dbo.Categories (CategoryId, CategoryName, Description, CreatedBy, CreatedOn)
	VALUES (5, 'Sports', 'Fitness and sports equipment', 'SeedScript', '2026-11-01');
SET IDENTITY_INSERT dbo.Categories OFF;

-- Suppliers
SET IDENTITY_INSERT dbo.Suppliers ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers WHERE SupplierId = 1)
	INSERT dbo.Suppliers (SupplierId, CompanyName, ContactName, Phone, CreatedBy, CreatedOn)
	VALUES (1, 'TechSource India', 'Rahul Sharma', '9876501001', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers WHERE SupplierId = 2)
	INSERT dbo.Suppliers (SupplierId, CompanyName, ContactName, Phone, CreatedBy, CreatedOn)
	VALUES (2, 'FashionMart Pvt Ltd', 'Priya Patel', '9876501002', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers WHERE SupplierId = 3)
	INSERT dbo.Suppliers (SupplierId, CompanyName, ContactName, Phone, CreatedBy, CreatedOn)
	VALUES (3, 'HomeNeeds Wholesale', 'Arjun Mehta', '9876501003', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers WHERE SupplierId = 4)
	INSERT dbo.Suppliers (SupplierId, CompanyName, ContactName, Phone, CreatedBy, CreatedOn)
	VALUES (4, 'Knowledge Books', 'Neha Gupta', '9876501004', 'SeedScript', '2026-11-01');
SET IDENTITY_INSERT dbo.Suppliers OFF;

-- Employees
SET IDENTITY_INSERT dbo.Employees ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeId = 1)
	INSERT dbo.Employees (EmployeeId, FullName, Role, Email, CreatedBy, CreatedOn)
	VALUES (1, 'Amit Kumar', 'Sales Manager', 'amit.kumar@example.com', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeId = 2)
	INSERT dbo.Employees (EmployeeId, FullName, Role, Email, CreatedBy, CreatedOn)
	VALUES (2, 'Sneha Reddy', 'Sales Executive', 'sneha.reddy@example.com', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeId = 3)
	INSERT dbo.Employees (EmployeeId, FullName, Role, Email, CreatedBy, CreatedOn)
	VALUES (3, 'Vikas Singh', 'Customer Support', 'vikas.singh@example.com', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Employees WHERE EmployeeId = 4)
	INSERT dbo.Employees (EmployeeId, FullName, Role, Email, CreatedBy, CreatedOn)
	VALUES (4, 'Kavya Nair', 'Warehouse Coordinator', 'kavya.nair@example.com', 'SeedScript', '2026-11-01');
SET IDENTITY_INSERT dbo.Employees OFF;

-- Shippers
SET IDENTITY_INSERT dbo.Shippers ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Shippers WHERE ShipperId = 1)
	INSERT dbo.Shippers (ShipperId, CompanyName, Phone, CreatedBy, CreatedOn)
	VALUES (1, 'FastTrack Logistics', '18001002001', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Shippers WHERE ShipperId = 2)
	INSERT dbo.Shippers (ShipperId, CompanyName, Phone, CreatedBy, CreatedOn)
	VALUES (2, 'QuickMove Couriers', '18001002002', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Shippers WHERE ShipperId = 3)
	INSERT dbo.Shippers (ShipperId, CompanyName, Phone, CreatedBy, CreatedOn)
	VALUES (3, 'SafeShip Express', '18001002003', 'SeedScript', '2026-11-01');
SET IDENTITY_INSERT dbo.Shippers OFF;

-- Customers
SET IDENTITY_INSERT dbo.Customers ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId = 1)
	INSERT dbo.Customers (CustomerId, ContactName, Address, City, FullName, Email, Phone, CreatedBy, CreatedOn)
	VALUES (1, 'Rohan Joshi', '12 MG Road', 'Pune', 'Rohan Joshi', 'rohan.joshi@example.com', '9000000001', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId = 2)
	INSERT dbo.Customers (CustomerId, ContactName, Address, City, FullName, Email, Phone, CreatedBy, CreatedOn)
	VALUES (2, 'Ananya Iyer', '45 Lake View', 'Bengaluru', 'Ananya Iyer', 'ananya.iyer@example.com', '9000000002', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId = 3)
	INSERT dbo.Customers (CustomerId, ContactName, Address, City, FullName, Email, Phone, CreatedBy, CreatedOn)
	VALUES (3, 'Mohammed Ali', '78 Park Street', 'Mumbai', 'Mohammed Ali', 'mohammed.ali@example.com', '9000000003', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId = 4)
	INSERT dbo.Customers (CustomerId, ContactName, Address, City, FullName, Email, Phone, CreatedBy, CreatedOn)
	VALUES (4, 'Divya Shah', '9 Ring Road', 'Ahmedabad', 'Divya Shah', 'divya.shah@example.com', '9000000004', 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerId = 5)
	INSERT dbo.Customers (CustomerId, ContactName, Address, City, FullName, Email, Phone, CreatedBy, CreatedOn)
	VALUES (5, 'Sanjay Das', '23 Central Avenue', 'Kolkata', 'Sanjay Das', 'sanjay.das@example.com', '9000000005', 'SeedScript', '2026-11-01');
SET IDENTITY_INSERT dbo.Customers OFF;

-- Products
SET IDENTITY_INSERT dbo.Products ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 1)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (1, 'Wireless Mouse', 799.00, 150, 1, 1, 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 2)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (2, 'Mechanical Keyboard', 2499.00, 80, 1, 1, 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 3)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (3, 'Cotton T-Shirt', 599.00, 200, 2, 2, 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 4)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (4, 'Denim Jacket', 1899.00, 75, 2, 2, 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 5)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (5, 'Electric Kettle', 1299.00, 60, 3, 3, 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 6)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (6, 'Cookware Set', 3499.00, 45, 3, 3, 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 7)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (7, 'Programming Handbook', 899.00, 120, 4, 4, 'SeedScript', '2026-11-01');
IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductId = 8)
	INSERT dbo.Products (ProductId, ProductName, UnitPrice, UnitsInStock, CategoryId, SupplierId, CreatedBy, CreatedOn)
	VALUES (8, 'Yoga Mat', 999.00, 90, 5, 3, 'SeedScript', '2026-11-01');
SET IDENTITY_INSERT dbo.Products OFF;

-- Orders
SET IDENTITY_INSERT dbo.Orders ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderId = 1)
	INSERT dbo.Orders (OrderId, OrderDate, ShippedDate, CustomerId, EmployeeId, ShipperId, CreatedBy, CreatedOn)
	VALUES (1, '2026-11-10', '2026-11-12', 1, 1, 1, 'SeedScript', '2026-11-10');
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderId = 2)
	INSERT dbo.Orders (OrderId, OrderDate, ShippedDate, CustomerId, EmployeeId, ShipperId, CreatedBy, CreatedOn)
	VALUES (2, '2026-11-11', '2026-11-13', 2, 2, 2, 'SeedScript', '2026-11-11');
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderId = 3)
	INSERT dbo.Orders (OrderId, OrderDate, ShippedDate, CustomerId, EmployeeId, ShipperId, CreatedBy, CreatedOn)
	VALUES (3, '2026-11-12', NULL, 3, 1, 3, 'SeedScript', '2026-11-12');
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderId = 4)
	INSERT dbo.Orders (OrderId, OrderDate, ShippedDate, CustomerId, EmployeeId, ShipperId, CreatedBy, CreatedOn)
	VALUES (4, '2026-11-14', '2026-11-16', 4, 3, 1, 'SeedScript', '2026-11-14');
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderId = 5)
	INSERT dbo.Orders (OrderId, OrderDate, ShippedDate, CustomerId, EmployeeId, ShipperId, CreatedBy, CreatedOn)
	VALUES (5, '2026-11-15', NULL, 5, 2, 2, 'SeedScript', '2026-11-15');
IF NOT EXISTS (SELECT 1 FROM dbo.Orders WHERE OrderId = 6)
	INSERT dbo.Orders (OrderId, OrderDate, ShippedDate, CustomerId, EmployeeId, ShipperId, CreatedBy, CreatedOn)
	VALUES (6, '2026-11-18', '2026-11-20', 1, 4, 3, 'SeedScript', '2026-11-18');
SET IDENTITY_INSERT dbo.Orders OFF;

-- OrderDetails
SET IDENTITY_INSERT dbo.OrderDetails ON;
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 1)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (1, 1, 1, 2, 799.00, 'SeedScript', '2026-11-10');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 2)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (2, 1, 2, 1, 2499.00, 'SeedScript', '2026-11-10');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 3)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (3, 2, 3, 3, 599.00, 'SeedScript', '2026-11-11');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 4)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (4, 2, 4, 1, 1899.00, 'SeedScript', '2026-11-11');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 5)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (5, 3, 5, 2, 1299.00, 'SeedScript', '2026-11-12');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 6)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (6, 4, 6, 1, 3499.00, 'SeedScript', '2026-11-14');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 7)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (7, 5, 7, 2, 899.00, 'SeedScript', '2026-11-15');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 8)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (8, 6, 8, 2, 999.00, 'SeedScript', '2026-11-18');
IF NOT EXISTS (SELECT 1 FROM dbo.OrderDetails WHERE OrderDetailId = 9)
	INSERT dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, CreatedBy, CreatedOn)
	VALUES (9, 6, 1, 1, 799.00, 'SeedScript', '2026-11-18');
SET IDENTITY_INSERT dbo.OrderDetails OFF;

-- Invoices
SET IDENTITY_INSERT dbo.Invoices ON;
IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceId = 1)
	INSERT dbo.Invoices (InvoiceId, InvoiceDate, TotalAmount, IsPaid, OrderId, CreatedBy, CreatedOn)
	VALUES (1, '2026-11-10', 4097.00, 1, 1, 'SeedScript', '2026-11-10');
IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceId = 2)
	INSERT dbo.Invoices (InvoiceId, InvoiceDate, TotalAmount, IsPaid, OrderId, CreatedBy, CreatedOn)
	VALUES (2, '2026-11-11', 3696.00, 1, 2, 'SeedScript', '2026-11-11');
IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceId = 3)
	INSERT dbo.Invoices (InvoiceId, InvoiceDate, TotalAmount, IsPaid, OrderId, CreatedBy, CreatedOn)
	VALUES (3, '2026-11-12', 2598.00, 0, 3, 'SeedScript', '2026-11-12');
IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceId = 4)
	INSERT dbo.Invoices (InvoiceId, InvoiceDate, TotalAmount, IsPaid, OrderId, CreatedBy, CreatedOn)
	VALUES (4, '2026-11-14', 3499.00, 1, 4, 'SeedScript', '2026-11-14');
IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceId = 5)
	INSERT dbo.Invoices (InvoiceId, InvoiceDate, TotalAmount, IsPaid, OrderId, CreatedBy, CreatedOn)
	VALUES (5, '2026-11-15', 1798.00, 0, 5, 'SeedScript', '2026-11-15');
IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceId = 6)
	INSERT dbo.Invoices (InvoiceId, InvoiceDate, TotalAmount, IsPaid, OrderId, CreatedBy, CreatedOn)
	VALUES (6, '2026-11-18', 2797.00, 1, 6, 'SeedScript', '2026-11-18');
SET IDENTITY_INSERT dbo.Invoices OFF;

DBCC CHECKIDENT ('dbo.Categories', RESEED, 5);
DBCC CHECKIDENT ('dbo.Suppliers', RESEED, 4);
DBCC CHECKIDENT ('dbo.Employees', RESEED, 4);
DBCC CHECKIDENT ('dbo.Shippers', RESEED, 3);
DBCC CHECKIDENT ('dbo.Customers', RESEED, 5);
DBCC CHECKIDENT ('dbo.Products', RESEED, 8);
DBCC CHECKIDENT ('dbo.Orders', RESEED, 6);
DBCC CHECKIDENT ('dbo.OrderDetails', RESEED, 9);
DBCC CHECKIDENT ('dbo.Invoices', RESEED, 6);

COMMIT TRANSACTION;
PRINT 'Dummy data inserted successfully.';
GO
