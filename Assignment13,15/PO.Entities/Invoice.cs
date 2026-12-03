using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Entities;

public class Invoice : BaseEntity
{
    public int InvoiceId { get; set; }
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    public bool IsPaid { get; set; }

    // Foreign Key for 1-to-1 relationship with Order
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}
