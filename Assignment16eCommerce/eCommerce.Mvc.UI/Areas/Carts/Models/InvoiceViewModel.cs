using eCommerce.Domain.ViewModels;

namespace eCommerce.Mvc.UI.Areas.Carts.Models;

public class InvoiceViewModel
{
    public List<YourCartVM> Items { get; set; } = [];
    public string OrderId { get; set; } = string.Empty;
    public string PaymentId { get; set; } = string.Empty;
    public DateTime PaidAt { get; set; }
    public double Total => Items.Sum(item => item.TotalPrice);
}
