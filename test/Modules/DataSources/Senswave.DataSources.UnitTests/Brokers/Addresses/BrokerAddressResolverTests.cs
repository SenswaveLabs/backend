using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Senswave.DataSources.BrokerConnection.Addresses;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using System.Net;

namespace Senswave.DataSources.UnitTests.Brokers.Addresses;

[Trait("Collection", "UnitTests")]
public class BrokerAddressResolverTests
{
    [Fact]
    public void PrivateAddressesAreNotAllowedByDefault()
        => Assert.False(new BrokerOptions().AllowPrivateAddresses);

    [Theory]
    [InlineData("1.1.1.1")]
    [InlineData("2606:4700:4700::1111")]
    public async Task PublicAddressIsResolved(string host)
    {
        // Act
        var result = await CreateResolver().Resolve(host, CancellationToken.None);

        // Assert
        Assert.Equal([IPAddress.Parse(host)], result.Data);
    }

    [Theory]
    [InlineData("localhost")]
    [InlineData("127.0.0.1")]
    [InlineData("127.1")]
    [InlineData("2130706433")]
    [InlineData("0x7f000001")]
    [InlineData("0177.0.0.1")]
    [InlineData("::1")]
    [InlineData("[::1]")]
    [InlineData("192.168.193.2")]
    [InlineData("::ffff:169.254.169.254")]
    public async Task InternalAddressIsRejected(string host)
    {
        // Act
        var result = await CreateResolver().Resolve(host, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task PrivateAddressIsResolvedWhenAllowed()
    {
        // Act
        var result = await CreateResolver(allowPrivateAddresses: true).Resolve("127.0.0.1", CancellationToken.None);

        // Assert
        Assert.Equal([IPAddress.Loopback], result.Data);
    }

    [Fact]
    public async Task InvalidHostIsNotResolved()
    {
        // Act
        var result = await CreateResolver().Resolve(new string('a', 300), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
    }

    private static BrokerAddressResolver CreateResolver(bool allowPrivateAddresses = false)
        => new(
            Options.Create(new BrokerOptions { AllowPrivateAddresses = allowPrivateAddresses }),
            NullLogger<BrokerAddressResolver>.Instance);
}
