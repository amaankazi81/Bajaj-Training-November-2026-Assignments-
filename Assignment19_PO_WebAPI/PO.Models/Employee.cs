using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Employee : Person
{
    public int EmployeeId { get; set; }

    public string? Role { get; set; }

    // Navigation property: One Employee -> Many Orders
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
