namespace Assignment3;
internal class SingleResponsibilityPrinciple
{

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }
    }

    // Responsibility 1: Salary calculation
    public class SalaryCalculator
    {
        public double CalculateSalary(Employee employee)
        {
            return employee.Salary + 5000;
        }
    }

    // Responsibility 2: Database operations
    public class EmployeeRepository
    {
        public void Save(Employee employee)
        {
            Console.WriteLine("Employee saved to database");
        }
    }

    // Responsibility 3: Report generation
    public class EmployeeReport
    {
        public void Generate(Employee employee)
        {
            Console.WriteLine("Employee report generated");
        }
    }

}
