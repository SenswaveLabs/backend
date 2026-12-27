using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Senswave.DataSources.IntegrationTests.Brokers.Clients;

public sealed class FakeBroker : IAsyncDisposable
{
    private const byte ConnectType = 1;
    private const byte PublishHeader = 0x30;
    private const byte SubscribeType = 8;

    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly CancellationTokenSource _stop = new();
    private readonly bool _isV5;
    private readonly Task _acceptLoop;

    private int _connections;
    private TcpClient? _current;

    public FakeBroker(bool isV5)
    {
        _isV5 = isV5;
        _listener.Start();
        _acceptLoop = AcceptConnections();
    }

    public int Port => ((IPEndPoint)_listener.LocalEndpoint).Port;

    public int Connections => Volatile.Read(ref _connections);

    public byte[] ReceivedConnect { get; private set; } = [];

    public byte[] InsteadOfConnAck { get; set; } = [];

    public byte[] AfterSubAck { get; set; } = [];

    // Header of a PUBLISH packet, without the body it declares.
    public static byte[] DeclarePublish(int length) => [PublishHeader, .. EncodeLength(length)];

    public byte[] Publish(string topic, int payloadLength)
    {
        var topicBytes = Encoding.UTF8.GetBytes(topic);
        byte[] properties = _isV5 ? [0] : [];
        byte[] body =
        [
            (byte)(topicBytes.Length >> 8), (byte)topicBytes.Length, .. topicBytes,
            .. properties,
            .. Enumerable.Repeat((byte)'a', payloadLength)
        ];

        return [.. DeclarePublish(body.Length), .. body];
    }

    public void CloseConnection() => _current?.Close();

    public async ValueTask DisposeAsync()
    {
        await _stop.CancelAsync();
        _listener.Stop();
        await _acceptLoop;
        _stop.Dispose();
    }

    private async Task AcceptConnections()
    {
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                using var connection = await _listener.AcceptTcpClientAsync(_stop.Token);
                _current = connection;
                Interlocked.Increment(ref _connections);
                await Serve(connection.GetStream());
            }
        }
        catch (Exception e) when (e is OperationCanceledException or SocketException)
        {
        }
    }

    private async Task Serve(NetworkStream stream)
    {
        try
        {
            while (true)
            {
                var (type, body) = await ReadPacket(stream);

                if (type == ConnectType)
                {
                    ReceivedConnect = body;
                    await stream.WriteAsync(InsteadOfConnAck.Length > 0 ? InsteadOfConnAck : ConnAck(), _stop.Token);
                }

                if (type == SubscribeType)
                    await stream.WriteAsync((byte[])[.. SubAck(body), .. AfterSubAck], _stop.Token);
            }
        }
        catch (Exception e) when (e is IOException or ObjectDisposedException)
        {
        }
    }

    private async Task<(int Type, byte[] Body)> ReadPacket(NetworkStream stream)
    {
        var header = new byte[1];
        await stream.ReadExactlyAsync(header, _stop.Token);

        var length = 0;
        var shift = 0;
        var encoded = new byte[1];

        do
        {
            await stream.ReadExactlyAsync(encoded, _stop.Token);
            length |= (encoded[0] & 0x7F) << shift;
            shift += 7;
        }
        while ((encoded[0] & 0x80) != 0);

        var body = new byte[length];
        await stream.ReadExactlyAsync(body, _stop.Token);

        return (header[0] >> 4, body);
    }

    private byte[] ConnAck() => _isV5 ? [0x20, 3, 0, 0, 0] : [0x20, 2, 0, 0];

    private byte[] SubAck(byte[] subscribe) => _isV5
        ? [0x90, 4, subscribe[0], subscribe[1], 0, 0]
        : [0x90, 3, subscribe[0], subscribe[1], 0];

    private static byte[] EncodeLength(int length)
    {
        var encoded = new List<byte>();

        do
        {
            var value = length & 0x7F;
            length >>= 7;
            encoded.Add((byte)(length > 0 ? value | 0x80 : value));
        }
        while (length > 0);

        return [.. encoded];
    }
}
