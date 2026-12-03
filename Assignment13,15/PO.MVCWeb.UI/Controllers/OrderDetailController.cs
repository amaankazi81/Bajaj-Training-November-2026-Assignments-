using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class OrderDetailController : Controller
{
    private readonly OrderDetailService _orderDetailService;

    public OrderDetailController(OrderDetailService orderDetailService)
    {
        _orderDetailService = orderDetailService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<OrderDetail> orderDetails;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid orderDetail ID.";
            orderDetails = new List<OrderDetail>();
        }
        else if (id.HasValue)
        {
            var orderDetail = await _orderDetailService.GetOrderDetailDetailsAsync(id.Value);
            orderDetails = orderDetail is null
                ? new List<OrderDetail>()
                : new List<OrderDetail> { orderDetail };

            if (orderDetail is null)
            {
                ViewData["ErrorMessage"] = $"No orderDetail found with ID {id.Value}.";
            }
        }
        else
        {
            orderDetails = await _orderDetailService.GetAllOrderDetailAsync();
            if (orderDetails.Count == 0)
            {
                ViewData["ErrorMessage"] = "No orderDetail found.";
            }
        }

        return View(orderDetails);
    }
}
