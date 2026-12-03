namespace eCommerce.Mvc.UI.CiustomMiddleware;

public class LoggingMiddleware (RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        Console.WriteLine($"Before Class Middleware: {context.Request.Path}");
           await next(context);
        Console.WriteLine($"After Class Middleware: {context.Response.StatusCode}");
    }
}
