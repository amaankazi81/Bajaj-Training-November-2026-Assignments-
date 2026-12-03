using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace ProductCRUDOperations;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Assignment 10 - Product CRUD Operations!");
        string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=AdoDotNetAssignment10;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        using (SqlConnection connection = new SqlConnection(connectionString))
        using (SqlDataAdapter productAdapter = new SqlDataAdapter("SELECT * FROM Products", connection))
        {
            productAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            using SqlCommandBuilder commandBuilder = new SqlCommandBuilder(productAdapter);

            DataTable products = new DataTable("Products");
            productAdapter.Fill(products);

            if (products.PrimaryKey.Length != 1)
            {
                Console.WriteLine("Products must have a single primary key for update and delete operations.");
                return;
            }

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\nChoose a Product operation:");
                Console.WriteLine("1. Read products");
                Console.WriteLine("2. Create product");
                Console.WriteLine("3. Update product");
                Console.WriteLine("4. Delete product");
                Console.WriteLine("5. Exit");
                Console.Write("Choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ReadProducts(products);
                        break;
                    case "2":
                        CreateProduct(products, productAdapter);
                        break;
                    case "3":
                        UpdateProduct(products, productAdapter);
                        break;
                    case "4":
                        DeleteProduct(products, productAdapter);
                        break;
                    case "5":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Enter a number from 1 to 5.");
                        break;
                }
            }
        }
    }

    private static void ReadProducts(DataTable products)
    {
        if (products.Rows.Count == 0)
        {
            Console.WriteLine("No products found.");
            return;
        }

        foreach (DataRow row in products.Rows)
        {
            Console.WriteLine(string.Join(", ", products.Columns
                .Cast<DataColumn>()
                .Select(column => $"{column.ColumnName}: {FormatValue(row[column])}")));
        }
    }

    private static void CreateProduct(DataTable products, SqlDataAdapter productAdapter)
    {
        DataRow product = products.NewRow();
        foreach (DataColumn column in GetEditableColumns(products))
        {
            object? value = ReadColumnValue(column, isUpdate: false, currentValue: null);
            if (value is null && !column.AllowDBNull)
            {
                return;
            }

            product[column] = value ?? DBNull.Value;
        }

        products.Rows.Add(product);
        productAdapter.Update(products);
        Console.WriteLine("Product created successfully.");
    }

    private static void UpdateProduct(DataTable products, SqlDataAdapter productAdapter)
    {
        DataRow? product = FindProduct(products);
        if (product is null)
        {
            return;
        }

        foreach (DataColumn column in GetEditableColumns(products))
        {
            object? value = ReadColumnValue(column, isUpdate: true, currentValue: product[column]);
            if (value is not null)
            {
                product[column] = value;
            }
        }

        productAdapter.Update(products);
        Console.WriteLine("Product updated successfully.");
    }

    private static void DeleteProduct(DataTable products, SqlDataAdapter productAdapter)
    {
        DataRow? product = FindProduct(products);
        if (product is null)
        {
            return;
        }

        Console.Write("Delete this product? (y/n): ");
        if (!string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Delete cancelled.");
            return;
        }

        product.Delete();
        productAdapter.Update(products);
        Console.WriteLine("Product deleted successfully.");
    }

    private static DataRow? FindProduct(DataTable products)
    {
        DataColumn keyColumn = products.PrimaryKey[0];
        Console.Write($"{keyColumn.ColumnName}: ");
        string? input = Console.ReadLine();

        try
        {
            object key = Convert.ChangeType(input, keyColumn.DataType, CultureInfo.InvariantCulture);
            DataRow? product = products.Rows.Find(key);
            if (product is null)
            {
                Console.WriteLine($"Product with {keyColumn.ColumnName} '{input}' was not found.");
            }

            return product;
        }
        catch (FormatException)
        {
            Console.WriteLine($"Invalid {keyColumn.ColumnName}.");
            return null;
        }
        catch (InvalidCastException)
        {
            Console.WriteLine($"Invalid {keyColumn.ColumnName}.");
            return null;
        }
        catch (OverflowException)
        {
            Console.WriteLine($"Invalid {keyColumn.ColumnName}.");
            return null;
        }
    }

    private static IEnumerable<DataColumn> GetEditableColumns(DataTable products)
    {
        HashSet<DataColumn> primaryKeyColumns = new HashSet<DataColumn>(products.PrimaryKey);
        return products.Columns
            .Cast<DataColumn>()
            .Where(column => !primaryKeyColumns.Contains(column) && !column.AutoIncrement && !column.ReadOnly);
    }

    private static object? ReadColumnValue(DataColumn column, bool isUpdate, object? currentValue)
    {
        while (true)
        {
            string action = isUpdate ? "New " : string.Empty;
            string current = isUpdate ? $" (current: {FormatValue(currentValue ?? DBNull.Value)}; Enter to keep)" : string.Empty;
            Console.Write($"{action}{column.ColumnName}{current}: ");
            string? input = Console.ReadLine();

            if (isUpdate && string.IsNullOrEmpty(input))
            {
                return null;
            }

            if (!isUpdate && string.IsNullOrWhiteSpace(input) && column.AllowDBNull)
            {
                return DBNull.Value;
            }

            if (string.IsNullOrWhiteSpace(input) && !column.AllowDBNull)
            {
                Console.WriteLine("A value is required.");
                continue;
            }

            try
            {
                if (column.DataType == typeof(string))
                {
                    return input!.Trim();
                }

                return Convert.ChangeType(input, column.DataType, CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                Console.WriteLine($"Enter a valid {column.DataType.Name} value.");
            }
            catch (InvalidCastException)
            {
                Console.WriteLine($"Values of type {column.DataType.Name} cannot be entered here.");
            }
            catch (OverflowException)
            {
                Console.WriteLine($"The value is outside the range for {column.DataType.Name}.");
            }
        }
    }

    private static string FormatValue(object value)
    {
        return value == DBNull.Value
            ? "(null)"
            : Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
    }
}
