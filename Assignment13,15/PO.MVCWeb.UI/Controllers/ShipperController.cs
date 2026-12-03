using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class ShipperController : Controller
{
    private readonly ShipperService _shipperService;

    public ShipperController(ShipperService shipperService)
    {
        _shipperService = shipperService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<Shipper> shippers;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid Shipper ID.";
            shippers = new List<Shipper>();
        }
        else if (id.HasValue)
        {
            var shipper = await _shipperService.GetShipperDetailsAsync(id.Value);
            shippers = shipper is null
                ? new List<Shipper>()
                : new List<Shipper> { shipper };

            if (shipper is null)
            {
                ViewData["ErrorMessage"] = $"No shippers found with ID {id.Value}.";
            }
        }
        else
        {
            shippers = await _shipperService.GetAllShipperAsync();
            if (shippers.Count == 0)
            {
                ViewData["ErrorMessage"] = "No shippers found.";
            }
        }

        return View(shippers);
    }
}
