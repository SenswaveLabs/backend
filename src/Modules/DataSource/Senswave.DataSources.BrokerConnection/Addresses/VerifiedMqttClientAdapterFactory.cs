using Microsoft.Extensions.Options;
using MQTTnet.Adapter;
using MQTTnet.Client;
using MQTTnet.Diagnostics;
using MQTTnet.Formatter;
using Senswave.DataSources.BrokerConnection.Channels;
using Senswave.DataSources.Domain.Brokers.Brokers.Options;

namespace Senswave.DataSources.BrokerConnection.Addresses;

public sealed class VerifiedMqttClientAdapterFactory(
    IBrokerAddressResolver addressResolver,
    IOptions<BrokerOptions> brokerOptions) : IMqttClientAdapterFactory
{
    public IMqttChannelAdapter CreateClientAdapter(MqttClientOptions options, MqttPacketInspector packetInspector, IMqttNetLogger logger)
    {
        if (options.ChannelOptions is not MqttClientTcpOptions tcpOptions)
            throw new NotSupportedException("Brokers are reached only over TCP.");

        var channel = new PacketSizeLimitingChannel(
            new VerifiedTcpChannel(options, tcpOptions, addressResolver),
            brokerOptions.Value.Client.MaximalSizeOfPacketInBytes);
        var bufferWriter = new MqttBufferWriter(options.WriterBufferSize, options.WriterBufferSizeMax);
        var formatter = new MqttPacketFormatterAdapter(options.ProtocolVersion, bufferWriter);

        return new MqttChannelAdapter(channel, formatter, logger)
        {
            AllowPacketFragmentation = options.AllowPacketFragmentation,
            PacketInspector = packetInspector,
        };
    }
}
