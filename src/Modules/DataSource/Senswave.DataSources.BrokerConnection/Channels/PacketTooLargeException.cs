using MQTTnet.Exceptions;

namespace Senswave.DataSources.BrokerConnection.Channels;

public sealed class PacketTooLargeException(int maximalSizeInBytes)
    : MqttCommunicationException($"Broker declared a packet larger than {maximalSizeInBytes} bytes.");
