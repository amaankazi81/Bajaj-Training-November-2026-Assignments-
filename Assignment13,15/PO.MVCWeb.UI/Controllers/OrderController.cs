using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class OrderController : Controller
{
    private readonly OrderService _orderService;

    public OrderController(OrderService orderService)
    {
        _orderService = orderService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<Order> orders;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid Order ID.";
            orders = new List<Order>();
        }
        else if (id.HasValue)
        {
            var order = await _orderService.GetOrderDetailsAsync(id.Value);
            orders = order is null
                ? new List<Order>()
                : new List<Order> { order };

            if (order is null)
            {
                ViewData["ErrorMessage"] = $"No Order found with ID {id.Value}.";
            }
        }
        else
        {
            orders = await _orderService.GetAllOrderAsync();
            if (orders.Count == 0)
            {
                ViewData["ErrorMessage"] = "No Order found.";
            }
        }

        return View(orders);
    }
}
