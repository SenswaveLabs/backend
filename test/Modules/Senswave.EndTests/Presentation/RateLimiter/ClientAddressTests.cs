using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Senswave.Api;
using Senswave.Api.RateLimiters;
using Senswave.TestInfrastructure.TestEnvironments.Limit;
using System.Threading.RateLimiting;

namespace Senswave.EndTests.Presentation.RateLimiter;

[Collection("Limits E2E Tests Collection")]
[Trait("Collection", "LimitsEndTests")]
public class ClientAddressTests(LimitTestEnvironment factory) : LimitFeatureTest(factory)
{
    private const int Limit = 10;
    private const int RequestsOverLimit = 5;

    private const string PublicPath = "api/version";
    private const string ModulePath = "api/v1/homes";

    private const string ProxyAddress = "172.30.0.5";
    private const string TrustedNetwork = "172.30.0.0/16";
    private const string ConnectingIpHeader = "CF-Connecting-IP";
    private const string ForwardedForHeader = "X-Forwarded-For";

    private static readonly Dictionary<(string?, string), WebApplicationFactory<Program>> Hosts = [];

    private static int LastAddress;

    #region Public

    [Fact]
    public async Task Public_ConstantForwardedFor_IsLimited()
    {
        // Arrange
        var host = GetHost();
        using var client = CreateClient(host, NewAddress());

        // Act
        var accepted = await CountAccepted(client, PublicPath,
            (request, _) => request.Headers.Add("X-Forwarded-For", "203.0.113.7"));

        // Assert
        Assert.Equal(Limit, accepted);
    }

    [Fact]
    public async Task Public_RandomForwardedFor_IsLimited()
    {
        // Arrange
        var host = GetHost();
        using var client = CreateClient(host, NewAddress());

        // Act
        var accepted = await CountAccepted(client, PublicPath,
            (request, _) => request.Headers.Add("X-Forwarded-For", $"{Guid.NewGuid()}, 203.0.113.7"));

        // Assert
        Assert.Equal(Limit, accepted);
    }

    [Theory]
    [InlineData(ConnectingIpHeader)]
    [InlineData(ForwardedForHeader)]
    public async Task Public_HeaderFromUntrustedAddress_IsIgnored(string header)
    {
        // Arrange
        var host = GetHost(TrustedNetwork, header);
        using var client = CreateClient(host, NewAddress());

        // Act
        var accepted = await CountAccepted(client, PublicPath,
            (request, i) => request.Headers.Add(header, $"203.0.113.{i}"));

        // Assert
        Assert.Equal(Limit, accepted);
    }

    [Fact]
    public async Task Public_ConnectingIpWithoutTrustedProxies_IsIgnored()
    {
        // Arrange
        var host = GetHost();
        using var client = CreateClient(host, NewAddress());

        // Act
        var accepted = await CountAccepted(client, PublicPath,
            (request, i) => request.Headers.Add(ConnectingIpHeader, $"203.0.113.{i}"));

        // Assert
        Assert.Equal(Limit, accepted);
    }

    [Theory]
    [InlineData(ProxyAddress)]
    [InlineData("::ffff:" + ProxyAddress)]
    public async Task Public_ClientsBehindTrustedProxy_HaveSeparateLimits(string proxyAddress)
    {
        // Arrange
        var host = GetHost(TrustedNetwork);
        using var client = CreateClient(host, proxyAddress);
        var (firstAddress, secondAddress) = (NewAddress(), NewAddress());

        // Act
        var first = await CountAccepted(client, PublicPath,
            (request, _) => request.Headers.Add(ConnectingIpHeader, firstAddress));
        var second = await CountAccepted(client, PublicPath,
            (request, _) => request.Headers.Add(ConnectingIpHeader, secondAddress));

        // Assert
        Assert.Equal(Limit, first);
        Assert.Equal(Limit, second);
    }

    [Fact]
    public async Task Public_AddressesOfOneIpv6Network_ShareLimit()
    {
        // Arrange
        var host = GetHost(TrustedNetwork);
        using var client = CreateClient(host, ProxyAddress);

        // Act
        var sameNetwork = await CountAccepted(client, PublicPath,
            (request, i) => request.Headers.Add(ConnectingIpHeader, $"2001:db8:1:1::{i + 1:x}"));
        var otherNetwork = await CountAccepted(client, PublicPath,
            (request, _) => request.Headers.Add(ConnectingIpHeader, "2001:db8:1:2::1"));

        // Assert
        Assert.Equal(Limit, sameNetwork);
        Assert.Equal(Limit, otherNetwork);
    }

    [Fact]
    public async Task Public_ForwardedFor_UsesOnlyAddressAddedByProxy()
    {
        // Arrange
        var host = GetHost(TrustedNetwork, ForwardedForHeader);
        using var client = CreateClient(host, ProxyAddress);
        var (firstAddress, secondAddress) = (NewAddress(), NewAddress());

        // Act
        var first = await CountAccepted(client, PublicPath,
            (request, i) => request.Headers.Add(ForwardedForHeader, $"192.0.2.{i}, {firstAddress}"));
        var second = await CountAccepted(client, PublicPath,
            (request, _) => request.Headers.Add(ForwardedForHeader, $"{Guid.NewGuid()}, {secondAddress}"));

        // Assert
        Assert.Equal(Limit, first);
        Assert.Equal(Limit, second);
    }

    [Theory]
    [InlineData(ConnectingIpHeader, ForwardedForHeader)]
    [InlineData(ForwardedForHeader, ConnectingIpHeader)]
    public async Task Public_HeaderThatIsNotSelected_IsIgnored(string selected, string notSelected)
    {
        // Arrange
        var host = GetHost(TrustedNetwork, selected);
        using var client = CreateClient(host, ProxyAddress);
        var address = NewAddress();

        // Act
        var onlyNotSelected = await CountAccepted(client, PublicPath,
            (request, i) => request.Headers.Add(notSelected, $"203.0.113.{i}"));
        var both = await CountAccepted(client, PublicPath, (request, i) =>
        {
            request.Headers.Add(selected, address);
            request.Headers.Add(notSelected, $"203.0.113.{i}");
        });

        // Assert
        Assert.Equal(Limit, onlyNotSelected);
        Assert.Equal(Limit, both);
    }

    #endregion

    #region Module

    [Fact]
    public async Task Module_RandomAuthorization_IsLimited()
    {
        // Arrange
        var host = GetHost();
        using var client = CreateClient(host, NewAddress());

        // Act
        var accepted = await CountAccepted(client, ModulePath,
            (request, _) => request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {Guid.NewGuid()}"));

        // Assert
        Assert.Equal(Limit, accepted);
    }

    [Fact]
    public async Task Module_UsersOnSameAddress_ShareLimit()
    {
        // Arrange
        var host = GetHost();
        var sharedAddress = NewAddress();
        using var firstClient = CreateClient(host, sharedAddress);
        using var secondClient = CreateClient(host, sharedAddress);
        using var otherAddressClient = CreateClient(host, NewAddress());
        await Tests.AuthorizeClient(firstClient, "user1@gmail.com");
        await Tests.AuthorizeClient(secondClient, "user2@gmail.com");
        await Tests.AuthorizeClient(otherAddressClient, "user1@gmail.com");

        // Act
        var first = await CountAccepted(firstClient, ModulePath);
        var second = await CountAccepted(secondClient, ModulePath);
        var otherAddress = await CountAccepted(otherAddressClient, ModulePath);

        // Assert
        Assert.Equal(Limit, first);
        Assert.Equal(0, second);
        Assert.Equal(Limit, otherAddress);
    }

    #endregion

    /// <summary>
    /// Tests share a host, because a host with the rate limiter on stays in memory until the end of the run.
    /// Each test uses its own client addresses, so tests do not share limits.
    /// </summary>
    private WebApplicationFactory<Program> GetHost(
        string? trustedProxy = null, string clientAddressHeader = ConnectingIpHeader)
    {
        var key = (trustedProxy, clientAddressHeader);

        if (!Hosts.TryGetValue(key, out var host))
            Hosts[key] = host = CreateHost(trustedProxy, clientAddressHeader);

        return host;
    }

    private WebApplicationFactory<Program> CreateHost(string? trustedProxy, string clientAddressHeader)
        => Factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
        {
            services.AddSingleton<IStartupFilter, RemoteAddressStartupFilter>();
            services.ReplaceOptions(new RateLimitersOptions
            {
                TrustedProxies = trustedProxy is null ? [] : [trustedProxy],
                ClientAddressHeader = clientAddressHeader,
                Module = CreateLimit(),
                Public = CreateLimit()
            });
        }));

    private static string NewAddress() => $"198.51.100.{++LastAddress}";

    private static TokenBucketRateLimiterOptions CreateLimit() => new()
    {
        TokenLimit = Limit,
        TokensPerPeriod = Limit,
        ReplenishmentPeriod = TimeSpan.FromHours(1)
    };

    private static HttpClient CreateClient(WebApplicationFactory<Program> host, string remoteAddress)
    {
        var client = host.CreateClient();
        client.DefaultRequestHeaders.Add(RemoteAddressStartupFilter.HeaderName, remoteAddress);

        return client;
    }

    private static async Task<int> CountAccepted(
        HttpClient client, string path, Action<HttpRequestMessage, int>? configure = null)
    {
        var accepted = 0;

        for (var i = 0; i < Limit + RequestsOverLimit; i++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            configure?.Invoke(request, i);

            using var response = await client.SendAsync(request);

            if (response.StatusCode != HttpStatusCode.TooManyRequests)
                accepted++;
        }

        return accepted;
    }
}
