using System.Diagnostics;
namespace ParcelTrack.Middleware
{
    public class RequestLogMiddleware
    {
        private readonly RequestDelegate _next;   // the rest of the line

        public RequestLogMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var requestId = Guid.NewGuid().ToString()[..8] ;
            context.Items["RequestId"] = requestId;
            context.Response.OnStarting(() =>
        
            {
                context.Response.Headers["X-Request-Id"] = requestId;
               return Task.CompletedTask;
        });
            Stopwatch watch = Stopwatch.StartNew();   // before
            await _next(context);
            watch.Stop();                            // after
            Console.WriteLine(context.Request.Method + " " + context.Request.Path
                + " -> " + context.Response.StatusCode
                + " in " + watch.ElapsedMilliseconds + " ms");
        }
    }
}