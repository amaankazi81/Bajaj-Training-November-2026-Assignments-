using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities;

public class Product : BaseEntity
{
    public int ProductId { get; set; }

    [Required, MaxLength(120)]
    public string ProductName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public int UnitsInStock { get; set; }

    // Foreign Keys
    public int CategoryId { get; set; }
    public int SupplierId { get; set; }

    // Navigation properties
    public Category Category { get; set; } = null!;
    public Supplier Supplier { get; set; } = null!;
    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

}
