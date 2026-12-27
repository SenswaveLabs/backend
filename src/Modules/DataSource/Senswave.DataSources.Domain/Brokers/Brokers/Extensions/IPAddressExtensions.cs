using System.Net;
using System.Net.Sockets;

namespace Senswave.DataSources.Domain.Brokers.Brokers.Extensions;

public static class IPAddressExtensions
{
    private static readonly IPNetwork[] NotPublicIPv4 =
    [
        IPNetwork.Parse("0.0.0.0/8"),       // unspecified, "this network"
        IPNetwork.Parse("10.0.0.0/8"),      // private
        IPNetwork.Parse("100.64.0.0/10"),   // carrier-grade NAT
        IPNetwork.Parse("127.0.0.0/8"),     // loopback
        IPNetwork.Parse("169.254.0.0/16"),  // link-local, cloud metadata
        IPNetwork.Parse("172.16.0.0/12"),   // private
        IPNetwork.Parse("192.0.0.0/24"),    // protocol assignments
        IPNetwork.Parse("192.0.2.0/24"),    // documentation
        IPNetwork.Parse("192.88.99.0/24"),  // 6to4 relay
        IPNetwork.Parse("192.168.0.0/16"),  // private
        IPNetwork.Parse("198.18.0.0/15"),   // benchmarking
        IPNetwork.Parse("198.51.100.0/24"), // documentation
        IPNetwork.Parse("203.0.113.0/24"),  // documentation
        IPNetwork.Parse("224.0.0.0/4"),     // multicast
        IPNetwork.Parse("240.0.0.0/4"),     // reserved, broadcast
    ];

    private static readonly IPNetwork GlobalUnicastIPv6 = IPNetwork.Parse("2000::/3");

    private static readonly IPNetwork[] NotPublicGlobalUnicastIPv6 =
    [
        IPNetwork.Parse("2001::/23"),       // protocol assignments, Teredo
        IPNetwork.Parse("2001:db8::/32"),   // documentation
        IPNetwork.Parse("2002::/16"),       // 6to4, embeds an IPv4 address
        IPNetwork.Parse("3fff::/20"),       // documentation
    ];

    public static bool IsPublic(this IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
            return address.MapToIPv4().IsPublic();

        if (address.AddressFamily == AddressFamily.InterNetwork)
            return !NotPublicIPv4.Any(network => network.Contains(address));

        return GlobalUnicastIPv6.Contains(address)
            && !NotPublicGlobalUnicastIPv6.Any(network => network.Contains(address))
            && !address.IsIsatap();
    }

    // The last 4 bytes of an ISATAP address are an IPv4 address, which can be private.
    private static bool IsIsatap(this IPAddress address)
        => address.GetAddressBytes().AsSpan(8, 4) is [0x00 or 0x02, 0x00, 0x5e, 0xfe];
}
