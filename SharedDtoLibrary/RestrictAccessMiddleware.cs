using Microsoft.AspNetCore.Http;

namespace SharedLibrary
{
    public class RestrictAccessMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            string h =  httpContext.Request.Path;
            var referrer = httpContext.Request.Headers["referrer"].FirstOrDefault();
            if (string.IsNullOrEmpty(referrer))
            {
                httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                await httpContext.Response.WriteAsync("Page not available.");
                return;
            }
            else
            {
                await next(httpContext);
            }
        }
    }
}
