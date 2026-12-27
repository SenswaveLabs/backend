using MQTTnet.Adapter;
using MQTTnet.Client;
using MQTTnet.Diagnostics;
using MQTTnet.Formatter;

namespace Senswave.DataSources.BrokerConnection.Addresses;

public sealed class VerifiedMqttClientAdapterFactory(IBrokerAddressResolver addressResolver) : IMqttClientAdapterFactory
{
    public IMqttChannelAdapter CreateClientAdapter(MqttClientOptions options, MqttPacketInspector packetInspector, IMqttNetLogger logger)
    {
        if (options.ChannelOptions is not MqttClientTcpOptions tcpOptions)
            throw new NotSupportedException("Brokers are reached only over TCP.");

        var channel = new VerifiedTcpChannel(options, tcpOptions, addressResolver);
        var bufferWriter = new MqttBufferWriter(options.WriterBufferSize, options.WriterBufferSizeMax);
        var formatter = new MqttPacketFormatterAdapter(options.ProtocolVersion, bufferWriter);

        return new MqttChannelAdapter(channel, formatter, logger)
        {
            AllowPacketFragmentation = options.AllowPacketFragmentation,
            PacketInspector = packetInspector,
        };
    }
}
