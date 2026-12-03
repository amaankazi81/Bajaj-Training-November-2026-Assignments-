using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace EmployeeCRUDOperations;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Assignment 10 - Employee CRUD Operations!");
        string connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=AdoDotNetAssignment10;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        using (SqlConnection cn = new SqlConnection(connectionString))
        using (SqlDataAdapter employeeDA = new SqlDataAdapter("SELECT * FROM Employees", cn))
        {
            employeeDA.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            using SqlCommandBuilder commandBuilder = new SqlCommandBuilder(employeeDA);

            DataTable employees = new DataTable("Employees");
            employeeDA.Fill(employees);

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\nChoose an Employee operation:");
                Console.WriteLine("1. Read employees");
                Console.WriteLine("2. Create employee");
                Console.WriteLine("3. Update employee");
                Console.WriteLine("4. Delete employee");
                Console.WriteLine("5. Exit");
                Console.Write("Choice: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        ReadEmployees(employees);
                        break;
                    case "2":
                        CreateEmployee(employees, employeeDA);
                        break;
                    case "3":
                        UpdateEmployee(employees, employeeDA);
                        break;
                    case "4":
                        DeleteEmployee(employees, employeeDA);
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

    private static void ReadEmployees(DataTable employees)
    {
        if (employees.Rows.Count == 0)
        {
            Console.WriteLine("No employees found.");
            return;
        }

        foreach (DataRow row in employees.Rows)
        {
            Console.WriteLine(
                $"ID: {row["EmployeeId"]}, " +
                $"Name: {row["FirstName"]} {row["LastName"]}, " +
                $"Email: {row["Email"]}, " +
                $"Phone: {row["Phone"]}, " +
                $"Hire date: {row["HireDate"]}, " +
                $"Salary: {row["Salary"]}");
        }
    }

    private static void CreateEmployee(DataTable employees, SqlDataAdapter employeeDA)
    {
        Console.Write("First name: ");
        string? firstName = Console.ReadLine();
        Console.Write("Last name: ");
        string? lastName = Console.ReadLine();
        Console.Write("Email: ");
        string? email = Console.ReadLine();
        Console.Write("Phone: ");
        string? phone = Console.ReadLine();

        if (!TryReadHireDate(out DateTime hireDate) || !TryReadSalary(out decimal salary) ||
            string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
        {
            Console.WriteLine("All employee fields are required, and the date and salary must be valid.");
            return;
        }

        DataRow newEmployee = employees.NewRow();
        newEmployee["FirstName"] = firstName.Trim();
        newEmployee["LastName"] = lastName.Trim();
        newEmployee["Email"] = email.Trim();
        newEmployee["Phone"] = phone.Trim();
        newEmployee["HireDate"] = hireDate;
        newEmployee["Salary"] = salary;
        employees.Rows.Add(newEmployee);
        employeeDA.Update(employees);
        Console.WriteLine("Employee created successfully.");
    }

    private static void UpdateEmployee(DataTable employees, SqlDataAdapter employeeDA)
    {
        DataRow? employee = FindEmployee(employees);
        if (employee is null)
        {
            return;
        }

        Console.Write("New first name: ");
        string? firstName = Console.ReadLine();
        Console.Write("New last name: ");
        string? lastName = Console.ReadLine();
        Console.Write("New email: ");
        string? email = Console.ReadLine();
        Console.Write("New phone: ");
        string? phone = Console.ReadLine();

        if (!TryReadHireDate(out DateTime hireDate) || !TryReadSalary(out decimal salary) ||
            string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
            string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone))
        {
            Console.WriteLine("All employee fields are required, and the date and salary must be valid.");
            return;
        }

        employee["FirstName"] = firstName.Trim();
        employee["LastName"] = lastName.Trim();
        employee["Email"] = email.Trim();
        employee["Phone"] = phone.Trim();
        employee["HireDate"] = hireDate;
        employee["Salary"] = salary;
        employeeDA.Update(employees);
        Console.WriteLine("Employee updated successfully.");
    }

    private static void DeleteEmployee(DataTable employees, SqlDataAdapter employeeDA)
    {
        DataRow? employee = FindEmployee(employees);
        if (employee is null)
        {
            return;
        }

        employee.Delete();
        employeeDA.Update(employees);
        Console.WriteLine("Employee deleted successfully.");
    }

    private static DataRow? FindEmployee(DataTable employees)
    {
        Console.Write("Employee ID: ");
        if (!int.TryParse(Console.ReadLine(), out int employeeId))
        {
            Console.WriteLine("Invalid employee ID.");
            return null;
        }

        DataRow? employee = employees.Rows.Find(employeeId);
        if (employee is null)
        {
            Console.WriteLine($"Employee with ID {employeeId} was not found.");
        }

        return employee;
    }

    private static bool TryReadHireDate(out DateTime hireDate)
    {
        Console.Write("Hire date (YYYY-MM-DD): ");
        return DateTime.TryParse(Console.ReadLine(), out hireDate);
    }

    private static bool TryReadSalary(out decimal salary)
    {
        Console.Write("Salary: ");
        return decimal.TryParse(Console.ReadLine(), out salary) && salary >= 0;
    }
}
