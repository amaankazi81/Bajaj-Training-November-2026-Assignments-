using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities;

public class OrderDetail : BaseEntity
{
    public int OrderDetailId { get; set; }

    // Foreign Keys
    public int OrderId { get; set; }
    public int ProductId { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    // Navigation properties
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
