using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities;

public class Customer : Person
{
    [Key]
    public int CustomerId { get; set; } //if we write Id or EntityNameId then it will became primary key and we didn't Key Attribute

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    public string? Email { get; set; }

    public string? Phone { get; set; }
    public string? Address { get; set; }

    //Navigation property: 1 Customer -> Many Orders
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
