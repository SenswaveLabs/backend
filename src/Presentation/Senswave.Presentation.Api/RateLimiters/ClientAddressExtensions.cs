using Microsoft.AspNetCore.HttpOverrides;
using System.Net;
using System.Net.Sockets;

namespace Senswave.Api.RateLimiters;

public static class ClientAddressExtensions
{
    private const int Ipv6NetworkBytes = 8;

    /// <summary>
    /// Replaces the address of the connection with the address that a trusted proxy reports.
    /// </summary>
    public static IApplicationBuilder UseTrustedProxies(this IApplicationBuilder app, RateLimitersOptions options)
    {
        // ForwardedHeadersMiddleware trusts every sender when it has no known networks.
        if (options.TrustedProxies.Length == 0)
            return app;

        var forwardedHeaders = new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor,
            ForwardedForHeaderName = options.ClientAddressHeader,
            // Only the last entry comes from the trusted proxy. The client can write all others.
            ForwardLimit = 1
        };

        forwardedHeaders.KnownProxies.Clear();
        forwardedHeaders.KnownIPNetworks.Clear();

        foreach (var network in options.TrustedProxies)
            forwardedHeaders.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));

        return app.UseForwardedHeaders(forwardedHeaders);
    }

    public static string? GetClientAddress(this HttpContext httpContext)
    {
        var address = httpContext.Connection.RemoteIpAddress;

        if (address is null || address.AddressFamily != AddressFamily.InterNetworkV6 || address.IsIPv4MappedToIPv6)
            return address?.ToString();

        // One IPv6 client usually owns a whole /64 network and can use any address in it.
        var bytes = address.GetAddressBytes();
        Array.Clear(bytes, Ipv6NetworkBytes, bytes.Length - Ipv6NetworkBytes);

        return new IPAddress(bytes).ToString();
    }
}
