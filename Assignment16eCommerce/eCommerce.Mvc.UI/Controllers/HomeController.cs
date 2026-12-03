using eCommerce.Mvc.UI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace eCommerce.Mvc.UI.Controllers;

[BajajController]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    [BajajActionMethod]
    public IActionResult Index()
    {
        HttpContext.Session.SetString("Inintialized", "true");
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var exceptionFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionFeature != null)
        {
            _logger.LogError(exceptionFeature.Error, "Unhandled exception at {Path}", exceptionFeature.Path);
        }

        ViewBag.RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult NotFound()
    {
        var statusCodeFeature = HttpContext.Features.Get<IStatusCodeReExecuteFeature>();
        ViewBag.OriginalPath = statusCodeFeature?.OriginalPath;
        return View();
    }

    [HttpGet("/test-exception")]
    public IActionResult TestException()
    {
        throw new InvalidOperationException("Test exception");
    }
}
