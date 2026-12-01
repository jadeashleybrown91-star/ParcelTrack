using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
namespace ParcelTrack.Filters;

public class ApiExceptionFilter : IExceptionFilter
{
    private readonly ILogger<ApiExceptionFilter> _logger;

    public ApiExceptionFilter(ILogger<ApiExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        _logger.LogError(context.Exception, "API error on {Path}", context.HttpContext.Request.Path);

        ProblemDetails problem = new ProblemDetails()
        {
            Status = 500,
            Title = "Something went wrong on the server",
            Detail = "The error was logged. Try again later."
        };

        ObjectResult result = new ObjectResult(problem);
        result.StatusCode = 500;
        context.Result = result;
        context.ExceptionHandled = true;
    }
}



