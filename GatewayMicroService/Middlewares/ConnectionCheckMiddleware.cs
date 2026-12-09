namespace GatewayMicroService.Middlewares
{
    public class ConnectionCheckMiddleware(RequestDelegate next)
    {
            public async Task Invoke(HttpContext httpContext)
            {

                // If the user is trying to reach a protected page and is authenticated,
                // then the next step is authorized.
                if (httpContext.User.Identity.IsAuthenticated)
                {
                    await next(httpContext);
                }
                else
                // If the user is trying to reach a protected page and is not authenticated,
                // then the next step is not invoked, an error message is diplayed.
                {
                    httpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await httpContext.Response.WriteAsync("Not authenticated.");
                    return;
                }    
            }
    }
}
