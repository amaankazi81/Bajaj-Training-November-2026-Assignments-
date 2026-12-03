using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class SupplierController : Controller
{
    private readonly SupplierService _supplierService;

    public SupplierController(SupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<Supplier> suppliers;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid Supplier ID.";
            suppliers = new List<Supplier>();
        }
        else if (id.HasValue)
        {
            var supplier = await _supplierService.GetSupplierDetailsAsync(id.Value);
            suppliers = supplier is null
                ? new List<Supplier>()
                : new List<Supplier> { supplier };

            if (supplier is null)
            {
                ViewData["ErrorMessage"] = $"No supplier found with ID {id.Value}.";
            }
        }
        else
        {
            suppliers = await _supplierService.GetAllSupplierAsync();
            if (suppliers.Count == 0)
            {
                ViewData["ErrorMessage"] = "No shippers found.";
            }
        }

        return View(suppliers);
    }
}
