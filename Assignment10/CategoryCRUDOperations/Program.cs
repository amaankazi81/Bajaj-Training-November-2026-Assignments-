using Microsoft.Data.SqlClient;
using System.Data;

namespace CategoryCRUDOperations;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Assignment 10 - Category CRUD Operations!");
        string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=AdoDotNetAssignment10;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        using (SqlConnection cn = new SqlConnection(connectionString))
        using (SqlDataAdapter categoryDA = new SqlDataAdapter("SELECT * FROM Categories", cn))
        {
            categoryDA.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            using SqlCommandBuilder commandBuilder = new SqlCommandBuilder(categoryDA);

            DataTable categories = new DataTable("Categories");
            categoryDA.Fill(categories);

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\nChoose a Category operation:");
                Console.WriteLine("1. Read categories");
                Console.WriteLine("2. Create category");
                Console.WriteLine("3. Update category");
                Console.WriteLine("4. Delete category");
                Console.WriteLine("5. Exit");
                Console.Write("Choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ReadCategories(categories);
                        break;
                    case "2":
                        CreateCategory(categories, categoryDA);
                        break;
                    case "3":
                        UpdateCategory(categories, categoryDA);
                        break;
                    case "4":
                        DeleteCategory(categories, categoryDA);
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

    private static void ReadCategories(DataTable categories)
    {
        if (categories.Rows.Count == 0)
        {
            Console.WriteLine("No categories found.");
            return;
        }

        foreach (DataRow row in categories.Rows)
        {
            Console.WriteLine(
                $"ID: {row["CategoryId"]}, " +
                $"Name: {row["CategoryName"]}, " +
                $"Description: {row["Description"]}");
        }
    }

    private static void CreateCategory(DataTable categories, SqlDataAdapter categoryDA)
    {
        Console.Write("Category name: ");
        string? name = Console.ReadLine();
        Console.Write("Description: ");
        string? description = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("Category name and description are required.");
            return;
        }

        DataRow newCategory = categories.NewRow();
        newCategory["CategoryName"] = name.Trim();
        newCategory["Description"] = description.Trim();
        categories.Rows.Add(newCategory);
        categoryDA.Update(categories);
        Console.WriteLine("Category created successfully.");
    }

    private static void UpdateCategory(DataTable categories, SqlDataAdapter categoryDA)
    {
        DataRow? category = FindCategory(categories);
        if (category is null)
        {
            return;
        }

        Console.Write("New category name: ");
        string? name = Console.ReadLine();
        Console.Write("New description: ");
        string? description = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
        {
            Console.WriteLine("Category name and description are required.");
            return;
        }

        category["CategoryName"] = name.Trim();
        category["Description"] = description.Trim();
        categoryDA.Update(categories);
        Console.WriteLine("Category updated successfully.");
    }

    private static void DeleteCategory(DataTable categories, SqlDataAdapter categoryDA)
    {
        DataRow? category = FindCategory(categories);
        if (category is null)
        {
            return;
        }

        category.Delete();
        categoryDA.Update(categories);
        Console.WriteLine("Category deleted successfully.");
    }

    private static DataRow? FindCategory(DataTable categories)
    {
        Console.Write("Category ID: ");
        if (!int.TryParse(Console.ReadLine(), out int categoryId))
        {
            Console.WriteLine("Invalid category ID.");
            return null;
        }

        DataRow? category = categories.Rows.Find(categoryId);
        if (category is null)
        {
            Console.WriteLine($"Category with ID {categoryId} was not found.");
        }

        return category;
    }
}
