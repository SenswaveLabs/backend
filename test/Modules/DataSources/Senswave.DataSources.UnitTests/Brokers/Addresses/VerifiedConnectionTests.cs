using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Adapter;
using MQTTnet.Client;
using MQTTnet.Diagnostics;
using MQTTnet.Exceptions;
using MQTTnet.Server;
using Senswave.DataSources.BrokerConnection.Addresses;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Senswave.DataSources.UnitTests.Brokers.Addresses;

[Trait("Collection", "UnitTests")]
public sealed class VerifiedConnectionTests : IDisposable
{
    private const string Host = "broker.example.com";

    private readonly CancellationTokenSource _timeout = new(TimeSpan.FromSeconds(20));

    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);

    public VerifiedConnectionTests() => _listener.Start();

    private int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    [Fact]
    public async Task ForbiddenAddressGetsNoConnection()
    {
        // Arrange
        var resolver = new BrokerAddressResolver(Options.Create(new BrokerOptions()), NullLogger<BrokerAddressResolver>.Instance);
        using var adapter = CreateAdapter(resolver, host: "127.0.0.1");

        // Act
        await Assert.ThrowsAsync<MqttCommunicationException>(() => adapter.ConnectAsync(_timeout.Token));

        // Assert
        Assert.False(_listener.Pending());
    }

    [Fact]
    public async Task ConnectionUsesTheCheckedAddressWithoutResolvingAgain()
    {
        // Arrange
        var resolver = new FakeBrokerAddressResolver(["127.0.0.1"], ["10.0.0.1"]);
        using var adapter = CreateAdapter(resolver);

        // Act
        await adapter.ConnectAsync(_timeout.Token);

        // Assert
        using var accepted = await _listener.AcceptTcpClientAsync(_timeout.Token);
        Assert.True(accepted.Connected);
        Assert.Equal(1, resolver.Calls);
    }

    [Fact]
    public async Task NextAddressIsUsedWhenTheFirstOneRefuses()
    {
        // Arrange
        using var adapter = CreateAdapter(new FakeBrokerAddressResolver(["::1", "127.0.0.1"]));

        // Act
        await adapter.ConnectAsync(_timeout.Token);

        // Assert
        using var accepted = await _listener.AcceptTcpClientAsync(_timeout.Token);
        Assert.True(accepted.Connected);
    }

    [Fact]
    public async Task ReconnectChecksTheAddressAgain()
    {
        // Arrange
        _listener.Stop();
        var serverOptions = new MqttServerOptionsBuilder()
            .WithDefaultEndpoint()
            .WithDefaultEndpointBoundIPAddress(IPAddress.Loopback)
            .WithDefaultEndpointBoundIPV6Address(IPAddress.None)
            .WithDefaultEndpointPort(GetFreePort())
            .Build();

        using var server = new MqttFactory().CreateMqttServer(serverOptions);
        await server.StartAsync();

        var connections = 0;
        server.ClientConnectedAsync += _ =>
        {
            connections++;
            return Task.CompletedTask;
        };

        var resolver = new FakeBrokerAddressResolver(["127.0.0.1"], ["127.0.0.1"], []);
        using var client = new MqttFactory().CreateMqttClient(CreateFactory(resolver));

        var clientOptions = new MqttClientOptionsBuilder()
            .WithTcpServer(Host, serverOptions.DefaultEndpointOptions.Port)
            .Build();

        // Act
        await client.ConnectAsync(clientOptions, _timeout.Token);
        await client.DisconnectAsync(cancellationToken: _timeout.Token);

        await client.ReconnectAsync(_timeout.Token);
        await client.DisconnectAsync(cancellationToken: _timeout.Token);

        await Assert.ThrowsAsync<MqttCommunicationException>(() => client.ReconnectAsync(_timeout.Token));

        // Assert
        Assert.False(client.IsConnected);
        Assert.Equal(3, resolver.Calls);
        Assert.Equal(2, connections);

        await server.StopAsync();
    }

    [Fact]
    public async Task TlsAsksForTheOriginalHostNameAndAcceptsItsCertificate()
    {
        // Arrange
        using var certificate = CreateCertificate(Host);
        using var adapter = CreateAdapter(new FakeBrokerAddressResolver(["127.0.0.1"]), TrustOnly(certificate));
        var serverName = AcceptTls(certificate);

        // Act
        await adapter.ConnectAsync(_timeout.Token);

        // Assert
        Assert.Equal(Host, await serverName);
    }

    [Theory]
    [InlineData("other.example.com")]
    [InlineData("127.0.0.1")]
    public async Task TlsRejectsCertificateOfAnotherHost(string certificateHost)
    {
        // Arrange
        using var certificate = CreateCertificate(certificateHost);
        using var adapter = CreateAdapter(new FakeBrokerAddressResolver(["127.0.0.1"]), TrustOnly(certificate));
        var serverName = AcceptTls(certificate);

        // Act
        var connecting = adapter.ConnectAsync(_timeout.Token);

        // Assert
        await Assert.ThrowsAsync<MqttCommunicationException>(() => connecting);
        Assert.Equal(Host, await serverName);
    }

    [Fact]
    public async Task TlsRejectsUntrustedCertificate()
    {
        // Arrange
        using var certificate = CreateCertificate(Host);
        using var adapter = CreateAdapter(new FakeBrokerAddressResolver(["127.0.0.1"]), new MqttClientTlsOptions { UseTls = true });
        var serverName = AcceptTls(certificate);

        // Act
        var connecting = adapter.ConnectAsync(_timeout.Token);

        // Assert
        await Assert.ThrowsAsync<MqttCommunicationException>(() => connecting);
        Assert.Equal(Host, await serverName);
    }

    public void Dispose()
    {
        _listener.Dispose();
        _timeout.Dispose();
    }

    private static VerifiedMqttClientAdapterFactory CreateFactory(IBrokerAddressResolver resolver)
        => new(resolver, Options.Create(new BrokerOptions()));

    private IMqttChannelAdapter CreateAdapter(
        IBrokerAddressResolver resolver, MqttClientTlsOptions? tlsOptions = null, string host = Host)
    {
        var builder = new MqttClientOptionsBuilder().WithTcpServer(host, Port);

        if (tlsOptions is not null)
            builder.WithTlsOptions(tlsOptions);

        return CreateFactory(resolver).CreateClientAdapter(builder.Build(), null!, MqttNetNullLogger.Instance);
    }

    private async Task<string> AcceptTls(X509Certificate2 certificate)
    {
        var serverName = string.Empty;

        using var accepted = await _listener.AcceptTcpClientAsync(_timeout.Token);
        await using var stream = new SslStream(accepted.GetStream());

        var options = new SslServerAuthenticationOptions
        {
            ServerCertificateSelectionCallback = (_, name) =>
            {
                serverName = name ?? string.Empty;
                return certificate;
            },
        };

        try
        {
            await stream.AuthenticateAsServerAsync(options, _timeout.Token);
        }
        catch (Exception ex) when (ex is IOException or System.Security.Authentication.AuthenticationException)
        {
            // The client closes the connection when it rejects the certificate.
        }

        return serverName;
    }

    private static MqttClientTlsOptions TrustOnly(X509Certificate2 certificate) => new()
    {
        UseTls = true,
        IgnoreCertificateRevocationErrors = true,
        TrustChain = [X509CertificateLoader.LoadCertificate(certificate.RawData)],
    };

    private static X509Certificate2 CreateCertificate(string host)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={host}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        var names = new SubjectAlternativeNameBuilder();

        if (IPAddress.TryParse(host, out var address))
            names.AddIpAddress(address);
        else
            names.AddDnsName(host);

        request.CertificateExtensions.Add(names.Build());

        var now = TimeProvider.System.GetUtcNow();
        using var certificate = request.CreateSelfSigned(now.AddDays(-1), now.AddDays(1));

        // Windows cannot use a certificate with a key that exists only in memory for TLS.
        return X509CertificateLoader.LoadPkcs12(certificate.Export(X509ContentType.Pfx), null);
    }

    private static int GetFreePort()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
