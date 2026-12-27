using MQTTnet.Channel;
using MQTTnet.Client;
using MQTTnet.Exceptions;
using MQTTnet.Implementations;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace Senswave.DataSources.BrokerConnection.Addresses;

public sealed class VerifiedTcpChannel(
    MqttClientOptions clientOptions,
    MqttClientTcpOptions tcpOptions,
    IBrokerAddressResolver addressResolver) : IMqttChannel
{
    private MqttTcpChannel? _connection;

    public string? Endpoint => _connection?.Endpoint;

    public bool IsSecureConnection => tcpOptions.TlsOptions?.UseTls == true;

    public X509Certificate2? ClientCertificate => _connection?.ClientCertificate;

    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        var addresses = await addressResolver.Resolve(tcpOptions.Server, cancellationToken);

        if (addresses.IsFailure)
            throw new MqttCommunicationException("The broker is not reachable.");

        _connection = await ConnectToFirstWorking(addresses.Data!, cancellationToken);
    }

    public Task DisconnectAsync(CancellationToken cancellationToken)
    {
        Dispose();

        return Task.CompletedTask;
    }

    public Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        => _connection?.ReadAsync(buffer, offset, count, cancellationToken) ?? Task.FromResult(0);

    public Task WriteAsync(ArraySegment<byte> buffer, bool isEndOfPacket, CancellationToken cancellationToken)
        => _connection?.WriteAsync(buffer, isEndOfPacket, cancellationToken)
            ?? throw new MqttCommunicationException("The TCP connection is closed.");

    public void Dispose() => _connection?.Dispose();

    private async Task<MqttTcpChannel> ConnectToFirstWorking(IPAddress[] addresses, CancellationToken cancellationToken)
    {
        foreach (var address in addresses.SkipLast(1))
        {
            try
            {
                return await Connect(address, cancellationToken);
            }
            catch (MqttCommunicationException) when (!cancellationToken.IsCancellationRequested)
            {
                continue;
            }
        }

        return await Connect(addresses[^1], cancellationToken);
    }

    private async Task<MqttTcpChannel> Connect(IPAddress address, CancellationToken cancellationToken)
    {
        var channel = new MqttTcpChannel(new MqttClientOptions
        {
            Timeout = clientOptions.Timeout,
            ChannelOptions = PinTo(address),
        });

        await channel.ConnectAsync(cancellationToken);

        return channel;
    }

    private MqttClientTcpOptions PinTo(IPAddress address)
    {
        // The socket gets the checked address, so TLS must be told the real host name.
        if (tcpOptions.TlsOptions is not null && string.IsNullOrEmpty(tcpOptions.TlsOptions.TargetHost))
            tcpOptions.TlsOptions.TargetHost = tcpOptions.Server;

        return new MqttClientTcpOptions
        {
            Server = address.ToString(),
            Port = tcpOptions.GetPort(),
            TlsOptions = tcpOptions.TlsOptions,
            AddressFamily = tcpOptions.AddressFamily,
            LocalEndpoint = tcpOptions.LocalEndpoint,
            BufferSize = tcpOptions.BufferSize,
            DualMode = tcpOptions.DualMode,
            LingerState = tcpOptions.LingerState,
            NoDelay = tcpOptions.NoDelay,
        };
    }
}
