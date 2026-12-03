using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class InvoiceController : Controller
{
    private readonly InvoiceService _invoiceService;

    public InvoiceController(InvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<Invoice> invoices;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid Invoice ID.";
            invoices = new List<Invoice>();
        }
        else if (id.HasValue)
        {
            var invoice = await _invoiceService.GetInvoiceDetailsAsync(id.Value);
            invoices = invoice is null
                ? new List<Invoice>()
                : new List<Invoice> { invoice };

            if (invoice is null)
            {
                ViewData["ErrorMessage"] = $"No Invoice found with ID {id.Value}.";
            }
        }
        else
        {
            invoices = await _invoiceService.GetAllInvoiceAsync();
            if (invoices.Count == 0)
            {
                ViewData["ErrorMessage"] = "No Invoice found.";
            }
        }

        return View(invoices);
    }
}

