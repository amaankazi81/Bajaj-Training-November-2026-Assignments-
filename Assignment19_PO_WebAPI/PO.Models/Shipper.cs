using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Shipper 
{
    public int ShipperId { get; set; }

    [Required, MaxLength(120)]
    public string CompanyName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    // Navigation property: One Shipper -> Many Orders
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
