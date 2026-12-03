using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filters;

public class NoStoreFilterAttribute : ResultFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        context.HttpContext.Response.Headers.CacheControl = "no-store, no-cache";
        context.HttpContext.Response.Headers.Pragma = "no-cache";
        context.HttpContext.Response.Headers.Expires = "0";
    }
}
