using System.ComponentModel.DataAnnotations;

namespace PO.Models;

public class Supplier : Person
{
    public int SupplierId { get; set; }

    [Required, MaxLength(120)]
    public string CompanyName { get; set; } = string.Empty;

    // Navigation property: One Supplier -> Many Products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
