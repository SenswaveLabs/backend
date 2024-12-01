using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Senswave.LiveUpdates.Api;

public static class LiveUpdatesExtensions
{
    public static IEndpointRouteBuilder UseLiveUpdates(this IEndpointRouteBuilder endpoints)
    {
        endpoints
            .MapHub<LiveUpdatesHub>("signalr/liveupdates/live");

        return endpoints;
    }
}
