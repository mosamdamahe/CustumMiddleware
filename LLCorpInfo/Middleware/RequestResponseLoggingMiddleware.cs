using System.Diagnostics;

namespace LLCorpInfo.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;
        public RequestResponseLoggingMiddleware(RequestDelegate next, ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context) 
        {
            _logger.LogInformation("Request started: {Path}", context.Request.Path);
            Debug.WriteLine("Request started");
            Debug.WriteLine($"path:{context.Request.Path}");

            await _next(context);  //create a pipeline
            Debug.WriteLine("Response finished");
            Debug.WriteLine($"Status Code:{context.Response.StatusCode}");
            _logger.LogInformation(" Response finished: {StatusCode}", context.Response.StatusCode);


        }
    }
}
