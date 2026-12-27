using Senswave.Abstractions.Resulting;
using System.Net;

namespace Senswave.DataSources.BrokerConnection.Addresses;

public interface IBrokerAddressResolver
{
    Task<Result<IPAddress[]>> Resolve(string host, CancellationToken cancellationToken);
}
