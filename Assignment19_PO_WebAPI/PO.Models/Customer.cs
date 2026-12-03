using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PO.Models;

public class Customer : Person
{
    [Key]
    public int CustomerId { get; set; } //if we write Id or EntityNameId then it will became primary key and we didn't Key Attribute

    //Navigation property: 1 Customer -> Many Orders
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
