using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Supplier : BaseEntity
{
    public int SupplierId { get; set; }

    [Required, MaxLength(120)]
    public string CompanyName { get; set; } = string.Empty;

    public string? ContactName { get; set; }
    public string? Phone { get; set; }

    // Navigation property: One Supplier -> Many Products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
