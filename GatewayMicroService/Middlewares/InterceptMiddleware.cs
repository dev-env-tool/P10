namespace GatewayMicroService.Middlewares
{
    public class InterceptMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext httpContext)
        {
            httpContext.Request.Headers["referrer"] = "Api-Gateway";
            await next(httpContext);
        }
    }
}
