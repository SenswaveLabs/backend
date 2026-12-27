using MQTTnet.Channel;
using System.Security.Cryptography.X509Certificates;

namespace Senswave.DataSources.BrokerConnection.Channels;

// MQTTnet allocates the whole size declared in the fixed header before it reads the body, so the
// declared size has to be rejected here, while the header is being read.
public sealed class PacketSizeLimitingChannel(IMqttChannel channel, int maximalSizeInBytes) : IMqttChannel
{
    private const int LengthBitsPerByte = 7;
    private const int LengthBitsMask = 0x7F;
    private const int ContinuationBit = 0x80;

    private bool _readingLength;
    private int _lengthShift;
    private int _declaredLength;
    private int _bodyBytesLeft;

    public string Endpoint => channel.Endpoint;

    public bool IsSecureConnection => channel.IsSecureConnection;

    public X509Certificate2 ClientCertificate => channel.ClientCertificate;

    public Task ConnectAsync(CancellationToken cancellationToken) => channel.ConnectAsync(cancellationToken);

    public Task DisconnectAsync(CancellationToken cancellationToken) => channel.DisconnectAsync(cancellationToken);

    public async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        var bytesRead = await channel.ReadAsync(buffer, offset, count, cancellationToken);

        CheckDeclaredSizes(buffer.AsSpan(offset, bytesRead));

        return bytesRead;
    }

    public Task WriteAsync(ArraySegment<byte> buffer, bool isEndOfPacket, CancellationToken cancellationToken)
        => channel.WriteAsync(buffer, isEndOfPacket, cancellationToken);

    public void Dispose() => channel.Dispose();

    private void CheckDeclaredSizes(ReadOnlySpan<byte> data)
    {
        while (!data.IsEmpty)
        {
            if (_bodyBytesLeft > 0)
            {
                var bodyBytes = Math.Min(_bodyBytesLeft, data.Length);
                _bodyBytesLeft -= bodyBytes;
                data = data[bodyBytes..];
                continue;
            }

            ReadHeaderByte(data[0]);
            data = data[1..];
        }
    }

    private void ReadHeaderByte(byte value)
    {
        if (!_readingLength)
        {
            _readingLength = true;
            _lengthShift = 0;
            _declaredLength = 0;
            return;
        }

        _declaredLength |= (value & LengthBitsMask) << _lengthShift;
        _lengthShift += LengthBitsPerByte;

        if (_declaredLength > maximalSizeInBytes)
            throw new PacketTooLargeException(maximalSizeInBytes);

        if ((value & ContinuationBit) != 0)
            return;

        _readingLength = false;
        _bodyBytesLeft = _declaredLength;
    }
}
