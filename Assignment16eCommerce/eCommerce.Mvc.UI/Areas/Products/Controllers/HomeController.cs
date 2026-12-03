using eCommerce.Application.Services;
using eCommerce.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace eCommerce.Mvc.UI.Areas.Products.Controllers;

[Area("Products")]
public class HomeController : Controller
{
    private readonly ProductsService _productsService;
    private readonly IMemoryCache _memoryCache;
    public HomeController(ProductsService productsService, IMemoryCache memoryCache)
    {
        _productsService = productsService;
        _memoryCache = memoryCache;
    }

    public async Task<IActionResult> Index()
    {
        return View(await GetCachedProductsAsync());
    }

    public async Task<IActionResult> CatWiseProducts(int id)
    {
        ViewBag.CategoryId = id;
        var products = (await GetCachedProductsAsync()).Where(product => product.CategoryId == id).ToList();
        return View("Index", products);
    }

    [HttpGet]
    public async Task<IActionResult> SearchProducts(string? search, string? shoeType, int page = 1, int? categoryId = null)
    {
        const int pageSize = 8;
        page = Math.Max(page, 1);

        var products = await GetCachedProductsAsync();
        var filteredProducts = products.AsEnumerable();
        if (categoryId.HasValue)
        {
            filteredProducts = filteredProducts.Where(product => product.CategoryId == categoryId.Value);
        }
        if (!string.IsNullOrWhiteSpace(search))
        {
            filteredProducts = filteredProducts.Where(product =>
                product.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                product.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(shoeType))
        {
            filteredProducts = filteredProducts.Where(product =>
                string.Equals(product.ShoeType, shoeType, StringComparison.OrdinalIgnoreCase));
        }

        var result = filteredProducts.ToList();
        var totalCount = result.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        page = Math.Min(page, Math.Max(totalPages, 1));
        var pageProducts = result.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        Response.Headers["X-Total-Count"] = totalCount.ToString();
        Response.Headers["X-Total-Pages"] = totalPages.ToString();
        Response.Headers["X-Current-Page"] = page.ToString();
        return PartialView("_ProductCards", pageProducts);
    }

    private async Task<List<Product>> GetCachedProductsAsync()
    {
        if (_memoryCache.TryGetValue("ProductsCache", out List<Product>? products) && products != null)
        {
            return products;
        }

        products = await _productsService.GetAllProductAsync();
        var options = new MemoryCacheEntryOptions
        {
            AbsoluteExpiration = DateTime.Now.AddMinutes(30),
            SlidingExpiration = TimeSpan.FromMinutes(5)
        };
        _memoryCache.Set("ProductsCache", products, options);
        return products;
    }

    public async Task<IActionResult> Details(int id)
    {
        var product = await _productsService.GetProductDetailsAsync(id);
        return View(product);
    }
}
