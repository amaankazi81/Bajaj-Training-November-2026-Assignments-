namespace PO.Entities;

public class Order : BaseEntity
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    public DateTime? ShippedDate { get; set; }

    // Foreign Keys
    public int CustomerId { get; set; }
    public int EmployeeId { get; set; }
    public int ShipperId { get; set; }

    // Navigation properties
    public Customer Customer { get; set; } = null!;
    public Employee Employee { get; set; } = null!;
    public Shipper Shipper { get; set; } = null!;

    public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    public Invoice? Invoice { get; set; } // 1-to-1 with Invoice

}
