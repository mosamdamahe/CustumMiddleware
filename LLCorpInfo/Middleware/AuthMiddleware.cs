namespace LLCorpInfo.Middleware
{
    public class AuthMiddleware
    {
        public readonly RequestDelegate _next;  
        public AuthMiddleware(RequestDelegate next)
        {
            _next = next;

        }
        public async Task Invoke(HttpContext context)
        {
            if (!context.Request.Headers.ContainsKey("Authorization"))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Unauthorized");
                return; //  pipeline stops here
            }
            await _next(context);   
        }
    }
}
