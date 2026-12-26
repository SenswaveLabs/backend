using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace Senswave.EndTests.Presentation.RateLimiter;

/// <summary>
/// The test server has no connection, so a test says in a header which address it connects from.
/// </summary>
internal sealed class RemoteAddressStartupFilter : IStartupFilter
{
    public const string HeaderName = "Test-Remote-Address";

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use((context, nextMiddleware) =>
        {
            if (IPAddress.TryParse(context.Request.Headers[HeaderName], out var address))
                context.Connection.RemoteIpAddress = address;

            return nextMiddleware(context);
        });

        next(app);
    };
}
