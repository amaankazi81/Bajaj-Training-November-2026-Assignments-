using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class CustomerController : Controller
{
    private readonly CustomerService _customerService;

    public CustomerController(CustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<Customer> customers;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid Customer ID.";
            customers = new List<Customer>();
        }
        else if (id.HasValue)
        {
            var customer = await _customerService.GetCustomerDetailsAsync(id.Value);
            customers = customer is null
                ? new List<Customer>()
                : new List<Customer> { customer };

            if (customer is null)
            {
                ViewData["ErrorMessage"] = $"No Customer found with ID {id.Value}.";
            }
        }
        else
        {
            customers = await _customerService.GetAllCustomerAsync();
            if (customers.Count == 0)
            {
                ViewData["ErrorMessage"] = "No Customers found.";
            }
        }

        return View(customers);
    }
}
