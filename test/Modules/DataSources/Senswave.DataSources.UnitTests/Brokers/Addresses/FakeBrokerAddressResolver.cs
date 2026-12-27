using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Addresses;
using System.Net;

namespace Senswave.DataSources.UnitTests.Brokers.Addresses;

/// <summary>
/// Gives the next answer on each call. An answer without addresses is a rejected host.
/// </summary>
public sealed class FakeBrokerAddressResolver(params string[][] answers) : IBrokerAddressResolver
{
    private readonly Queue<string[]> _answers = new(answers);

    public int Calls { get; private set; }

    public Task<Result<IPAddress[]>> Resolve(string host, CancellationToken cancellationToken)
    {
        Calls++;

        var addresses = _answers.Dequeue().Select(IPAddress.Parse).ToArray();

        return Task.FromResult(addresses.Length == 0
            ? Result<IPAddress[]>.Failure(Error.Failure("Rejected", "The host is rejected."))
            : Result<IPAddress[]>.Success(addresses));
    }
}
