using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace ParcelTrack.Filters;

public class RequireClientAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var client = context.HttpContext.Request.Headers["X-Client"].ToString();

        if (string.IsNullOrWhiteSpace(client))
        {
            context.Result = new BadRequestObjectResult(new { message = "Say which program is calling: add an X-Client header" });
            return;
        }

        var action = context.ActionDescriptor.RouteValues["action"];
        Console.WriteLine($"X-Client: {client} -> {action}");
        base.OnActionExecuting(context);
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        var client = context.HttpContext.Request.Headers["X-Client"].ToString();
        var action = context.ActionDescriptor.RouteValues["action"];
        if (!string.IsNullOrWhiteSpace(client))
            Console.WriteLine($"{action} finished.");
        base.OnActionExecuted(context);
    }
}
