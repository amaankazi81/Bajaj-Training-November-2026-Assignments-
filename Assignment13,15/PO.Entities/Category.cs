using System.ComponentModel.DataAnnotations;

namespace PO.Entities;

public class Category : BaseEntity
{
    public int CategoryId { get; set; }

    [Required, MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public string? Description { get; set; }

    //Navigation property: 1 Category -> M Products
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
