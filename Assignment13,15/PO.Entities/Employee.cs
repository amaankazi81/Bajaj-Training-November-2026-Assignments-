using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Employee : BaseEntity
{
    public int EmployeeId { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    public string? Role { get; set; }
    public string? Email { get; set; }

    // Navigation property: One Employee -> Many Orders
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
