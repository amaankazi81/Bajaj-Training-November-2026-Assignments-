using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace eCommerce.Mvc.UI.Filters;

public class CartQuantityFilterAttribute : Attribute, IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        if (context.ActionArguments.TryGetValue("quantity", out var value) && value is int quantity && quantity is < 1 or > 10)
        {
            context.Result = new BadRequestObjectResult("Quantity must be between 1 and 10!");
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("CartQuantityFilterAttribute Executed!");
    }

}
