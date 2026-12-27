using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.Domain.Brokers.Brokers.Extensions;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using System.Net;
using System.Net.Sockets;

namespace Senswave.DataSources.BrokerConnection.Addresses;

public sealed class BrokerAddressResolver(
    IOptions<BrokerOptions> options,
    ILogger<BrokerAddressResolver> logger) : IBrokerAddressResolver
{
    private static readonly Error HostNotResolved = Error.Failure("HostNotResolved", "The broker host could not be resolved.");
    private static readonly Error AddressNotAllowed = Error.Failure("AddressNotAllowed", "The broker host resolves to an address that is not public.");

    public async Task<Result<IPAddress[]>> Resolve(string host, CancellationToken cancellationToken)
    {
        IPAddress[] addresses;

        try
        {
            addresses = await Dns.GetHostAddressesAsync(host, cancellationToken);
        }
        catch (Exception ex) when (ex is SocketException or ArgumentException)
        {
            logger.LogInformation(ex, "[Broker url: {brokerUrl}] Broker host could not be resolved.", host);
            return Result<IPAddress[]>.Failure(HostNotResolved);
        }

        if (addresses.Length == 0)
            return Result<IPAddress[]>.Failure(HostNotResolved);

        if (!options.Value.AllowPrivateAddresses && !addresses.All(address => address.IsPublic()))
        {
            logger.LogWarning("[Broker url: {brokerUrl}] Broker host resolves to an address that is not public.", host);
            return Result<IPAddress[]>.Failure(AddressNotAllowed);
        }

        return Result<IPAddress[]>.Success(addresses);
    }
}
