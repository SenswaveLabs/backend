namespace Senswave.DataSources.Domain.Brokers.Options;

public class ClientOptions
{
    public const string SectionName = $"{BrokerOptions.SectionName}:Client";

    public int MilisecondSpanBetweenMessagesOnSameTopic { get; set; } = 500;
    public int MaximalSizeOfMessageInBytes { get; set; } = 4096;

    public int ReconnectAttempts { get; set; } = 5;
    public int ReconnectSpanFactor { get; set; } = 2;
    public int ReconnectMilisecondSpanBetweenAttempts { get; set; } = 10000;
}
