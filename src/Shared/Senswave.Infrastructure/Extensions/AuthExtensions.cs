using Microsoft.AspNetCore.Builder;

namespace Senswave.Infrastructure.Extensions;

public static class AuthExtensions
{
    private const string AuthorizationHeader = "authorization";

    public static IApplicationBuilder UseAppAuth(this IApplicationBuilder app)
    {
        app.Use(async (ctx, next) =>
        {
            if (ctx.Request.Headers.ContainsKey(AuthorizationHeader))
            {
                //ctx.Request.Headers.Remove(AuthorizationHeader);
            }

            await next();
        });

        return app;
    }
}
