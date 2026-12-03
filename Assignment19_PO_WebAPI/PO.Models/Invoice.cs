using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models;

public class Invoice 
{
    public int InvoiceId { get; set; }
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

    // Foreign Key for 1-to-1 relationship with Order
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}
