using Moq;
using MQTTnet.Channel;
using Senswave.DataSources.BrokerConnection.Channels;

namespace Senswave.DataSources.UnitTests.Brokers.Clients.Channels;

[Trait("Collection", "UnitTests")]
public class PacketSizeLimitingChannelTests
{
    private const int Limit = 200;

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    [InlineData(1024)]
    public async Task PassesPacketsUpToTheLimit(int chunkSize)
    {
        // Arrange
        byte[] data = [.. Packet(0), .. Packet(Limit), .. Packet(127), .. Packet(Limit)];

        // Act
        var read = await ReadAll(data, chunkSize);

        // Assert
        Assert.Equal(data, read);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(7)]
    [InlineData(1024)]
    public async Task RejectsPacketOverTheLimitAfterValidOne(int chunkSize)
    {
        // Arrange
        byte[] data = [.. Packet(Limit), .. Packet(Limit + 1)];

        // Act & Assert
        await Assert.ThrowsAsync<PacketTooLargeException>(() => ReadAll(data, chunkSize));
    }

    [Fact]
    public async Task RejectsLargestDeclaredLengthFromHeaderAlone()
    {
        // Arrange
        byte[] header = [0x30, 0xFF, 0xFF, 0xFF, 0x7F];

        // Act & Assert
        await Assert.ThrowsAsync<PacketTooLargeException>(() => ReadAll(header, 1));
    }

    private static byte[] Packet(int length)
    {
        byte[] encoded = length > 127 ? [(byte)((length & 0x7F) | 0x80), (byte)(length >> 7)] : [(byte)length];

        // 0xFF in the body would look like a huge length if the channel lost its place.
        return [0x30, .. encoded, .. Enumerable.Repeat((byte)0xFF, length)];
    }

    private static async Task<byte[]> ReadAll(byte[] data, int chunkSize)
    {
        var position = 0;
        var inner = new Mock<IMqttChannel>();
        inner.Setup(x => x.ReadAsync(It.IsAny<byte[]>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[] buffer, int offset, int count, CancellationToken _) =>
            {
                var size = Math.Min(count, data.Length - position);
                Array.Copy(data, position, buffer, offset, size);
                position += size;
                return size;
            });

        using var channel = new PacketSizeLimitingChannel(inner.Object, Limit);
        var read = new List<byte>();
        var target = new byte[chunkSize + 1];

        while (true)
        {
            var size = await channel.ReadAsync(target, 1, chunkSize, CancellationToken.None);

            if (size == 0)
                return [.. read];

            read.AddRange(target.AsSpan(1, size));
        }
    }
}
