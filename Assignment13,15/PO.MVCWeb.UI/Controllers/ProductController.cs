using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers;

public class ProductController : Controller
{
    private readonly ProductService _productService;

    public ProductController(ProductService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index(int? id)
    {
        List<Product> products;

        if (!ModelState.IsValid)
        {
            ViewData["ErrorMessage"] = "Please enter a valid Product ID.";
            products = new List<Product>();
        }
        else if (id.HasValue)
        {
            var product = await _productService.GetProductDetailsAsync(id.Value);
            products = product is null
                ? new List<Product>()
                : new List<Product> { product };

            if (product is null)
            {
                ViewData["ErrorMessage"] = $"No Product found with ID {id.Value}.";
            }
        }
        else
        {
            products = await _productService.GetAllProductAsync();
            if (products.Count == 0)
            {
                ViewData["ErrorMessage"] = "No Order found.";
            }
        }

        return View(products);
    }
}
