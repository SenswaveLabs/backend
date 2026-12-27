using Senswave.DataSources.Domain.Brokers.Brokers.Options;

namespace Senswave.DataSources.Domain.Brokers.Clients.Options;

public class ClientOptions
{
    public const string SectionName = $"{BrokerOptions.SectionName}:Client";

    public int MilisecondSpanBetweenMessagesOnSameTopic { get; set; } = 500;
    public int MaximalSizeOfMessageInBytes { get; set; } = 4096;

    // A larger packet closes the connection, while a message over MaximalSizeOfMessageInBytes is only
    // ignored. Keep this value well above that one, or one long retained message stops the client.
    // An MQTT 5 client also sends this value to the broker, which then should not send larger packets.
    public int MaximalSizeOfPacketInBytes { get; set; } = 262144;

    public int ReconnectAttempts { get; set; } = 5;
    public int ReconnectMilisecondSpanBetweenAttempts { get; set; } = 10000;

    public MqttV3Options MqttV3 { get; set; } = new();

    public ClientCleanupOptions ClientCleanup { get; set; } = new();
}
