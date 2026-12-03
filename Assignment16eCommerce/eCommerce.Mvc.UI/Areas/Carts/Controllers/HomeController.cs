using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using eCommerce.Application.Services;
using eCommerce.Domain;
using eCommerce.Domain.ViewModels;
using eCommerce.Mvc.UI.Areas.Carts.Models;
using eCommerce.Mvc.UI.Filters;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.Mvc.UI.Areas.Carts.Controllers;

[Area("Carts")]
public class HomeController(
    CartsService _cartsService,
    CartItemsService _cartItemsService,
    CommonQueriesServices _commonQueriesServices,
    IHttpClientFactory _httpClientFactory,
    IConfiguration _configuration,
    ILogger<HomeController> _logger) : Controller
{
    private const string PendingOrderSessionKey = "RazorpayOrderId";
    private const string PendingItemsSessionKey = "RazorpayOrderItems";
    private const string InvoiceSessionKey = "PaidInvoice";

    public async Task<IActionResult> YourCart()
    {
        var cartId = HttpContext.Session.GetInt32("CartId") ?? 0;
        var myCartItem = await _commonQueriesServices.GetYourCartItemsAsync(cartId);
        return View(myCartItem);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [CartQuantityFilter]
    public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
    {
        var cartId = HttpContext.Session.GetInt32("CartId");
        if (!cartId.HasValue || quantity is < 1 or > 10)
        {
            return BadRequest("Quantity must be between 1 and 10.");
        }

        await _cartItemsService.UpdateCartItemQuantityAsync(cartId.Value, cartItemId, quantity);
        return RedirectToAction(nameof(YourCart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        var cartId = HttpContext.Session.GetInt32("CartId");
        if (cartId.HasValue)
        {
            var cartItem = (await _cartItemsService.GetCartItemsByCartIdAsync(cartId.Value))
                .FirstOrDefault(item => item.CartItemId == cartItemId);
            if (cartItem != null)
            {
                await _cartItemsService.RemoveCartItem(cartItemId);
            }
        }

        return RedirectToAction(nameof(YourCart));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EmptyCart()
    {
        var cartId = HttpContext.Session.GetInt32("CartId");
        if (cartId.HasValue)
        {
            await _cartItemsService.EmptyCartAsync(cartId.Value);
        }

        return RedirectToAction(nameof(YourCart));
    }

    [CartQuantityFilter]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, int size = 7)
    {
        if (quantity is < 1 or > 10)
        {
            return BadRequest("Quantity must be between 1 and 10.");
        }

        if (HttpContext.Session.GetInt32("CartId") == null)
        {
            var cart = new Cart
            {
                CartDate = DateTime.Now,
                CustomerId = 1
            };
            await _cartsService.CreateNewCart(cart);
            HttpContext.Session.SetInt32("CartId", cart.CartId);
        }

        var cartItem = new CartItem
        {
            CartId = HttpContext.Session.GetInt32("CartId")!.Value,
            ProductId = productId,
            Quantity = quantity,
            Size = size
        };
        var result = await _cartItemsService.AddNewCartItem(cartItem);
        if (result > 0)
        {
            return RedirectToAction(nameof(YourCart));
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrder()
    {
        var keyId = _configuration["Razorpay:KeyId"];
        var keySecret = _configuration["Razorpay:KeySecret"];
        if (string.IsNullOrWhiteSpace(keyId) || string.IsNullOrWhiteSpace(keySecret))
        {
            return StatusCode(500, new { error = "Razorpay is not configured. Set Razorpay:KeyId and Razorpay:KeySecret on the server." });
        }

        var cartId = HttpContext.Session.GetInt32("CartId");
        if (!cartId.HasValue)
        {
            return BadRequest(new { error = "Your cart is empty." });
        }

        var items = await _commonQueriesServices.GetYourCartItemsAsync(cartId.Value);
        if (items.Count == 0)
        {
            return BadRequest(new { error = "Your cart is empty." });
        }

        var amountInPaise = (long)Math.Round((decimal)items.Sum(item => item.TotalPrice) * 100m, MidpointRounding.AwayFromZero);
        if (amountInPaise <= 0)
        {
            return BadRequest(new { error = "The order total must be greater than zero." });
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.razorpay.com/v1/orders");
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{keyId}:{keySecret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        request.Content = new StringContent(JsonSerializer.Serialize(new
        {
            amount = amountInPaise,
            currency = "INR",
            receipt = $"cart_{cartId.Value}_{Guid.NewGuid():N}"
        }), Encoding.UTF8, "application/json");

        string orderId;
        try
        {
            using var response = await _httpClientFactory.CreateClient().SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Razorpay order creation failed with status {StatusCode}.", response.StatusCode);
                return StatusCode(502, new { error = "Razorpay could not create the order. Please try again." });
            }

            using var responseJson = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            if (!responseJson.RootElement.TryGetProperty("id", out var orderIdElement) ||
                string.IsNullOrWhiteSpace(orderId = orderIdElement.GetString() ?? string.Empty))
            {
                _logger.LogWarning("Razorpay order response did not contain an order ID.");
                return StatusCode(502, new { error = "Razorpay returned an invalid order response." });
            }
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "Unable to contact Razorpay while creating an order.");
            return StatusCode(502, new { error = "Could not contact Razorpay. Please try again." });
        }
        catch (JsonException exception)
        {
            _logger.LogError(exception, "Razorpay returned an invalid order response.");
            return StatusCode(502, new { error = "Razorpay returned an invalid order response." });
        }

        HttpContext.Session.SetString(PendingOrderSessionKey, orderId);
        HttpContext.Session.SetString(PendingItemsSessionKey, JsonSerializer.Serialize(items));
        HttpContext.Session.Remove(InvoiceSessionKey);
        return Json(new { keyId, orderId, amount = amountInPaise, currency = "INR" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyPayment(
        string razorpay_order_id,
        string razorpay_payment_id,
        string razorpay_signature)
    {
        var keySecret = _configuration["Razorpay:KeySecret"];
        var expectedOrderId = HttpContext.Session.GetString(PendingOrderSessionKey);
        var serializedItems = HttpContext.Session.GetString(PendingItemsSessionKey);
        if (string.IsNullOrWhiteSpace(keySecret) || string.IsNullOrWhiteSpace(expectedOrderId) ||
            string.IsNullOrWhiteSpace(serializedItems) || razorpay_order_id != expectedOrderId ||
            string.IsNullOrWhiteSpace(razorpay_payment_id) || string.IsNullOrWhiteSpace(razorpay_signature))
        {
            return BadRequest(new { error = "Payment details could not be verified." });
        }

        var signaturePayload = Encoding.UTF8.GetBytes($"{expectedOrderId}|{razorpay_payment_id}");
        var expectedSignature = HMACSHA256.HashData(Encoding.UTF8.GetBytes(keySecret), signaturePayload);
        byte[] suppliedSignature;
        try
        {
            suppliedSignature = Convert.FromHexString(razorpay_signature);
        }
        catch (FormatException)
        {
            return BadRequest(new { error = "Payment signature is invalid." });
        }

        if (!CryptographicOperations.FixedTimeEquals(expectedSignature, suppliedSignature))
        {
            return BadRequest(new { error = "Payment signature is invalid." });
        }

        var items = JsonSerializer.Deserialize<List<YourCartVM>>(serializedItems);
        if (items == null || items.Count == 0)
        {
            return BadRequest(new { error = "Invoice items could not be loaded." });
        }

        var invoice = new InvoiceViewModel
        {
            Items = items,
            OrderId = expectedOrderId,
            PaymentId = razorpay_payment_id,
            PaidAt = DateTime.UtcNow
        };
        var cartId = HttpContext.Session.GetInt32("CartId");
        if (cartId.HasValue)
        {
            await _cartItemsService.EmptyCartAsync(cartId.Value);
        }

        HttpContext.Session.SetString(InvoiceSessionKey, JsonSerializer.Serialize(invoice));
        HttpContext.Session.Remove(PendingOrderSessionKey);
        HttpContext.Session.Remove(PendingItemsSessionKey);
        return Json(new { redirectUrl = Url.Action(nameof(Invoice)) });
    }

    [NoStoreFilter]
    public IActionResult Invoice()
    {
        var serializedInvoice = HttpContext.Session.GetString(InvoiceSessionKey);
        var invoice = serializedInvoice == null ? null : JsonSerializer.Deserialize<InvoiceViewModel>(serializedInvoice);
        return invoice == null ? RedirectToAction(nameof(YourCart)) : View(invoice);
    }

    [NoStoreFilter]
    public IActionResult DownloadInvoice()
    {
        var serializedInvoice = HttpContext.Session.GetString(InvoiceSessionKey);
        var invoice = serializedInvoice == null ? null : JsonSerializer.Deserialize<InvoiceViewModel>(serializedInvoice);
        if (invoice == null)
        {
            return NotFound("Invoice not found. Complete a payment first.");
        }

        var fileName = $"invoice-{invoice.OrderId}.pdf";
        return File(InvoicePdfBuilder.Build(invoice), "application/pdf", fileName);
    }
}
