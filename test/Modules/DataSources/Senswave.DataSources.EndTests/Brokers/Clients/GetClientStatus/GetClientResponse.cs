namespace Senswave.DataSources.EndTests.Brokers.Clients.GetClient;

public class GetClientResponse
{
    [JsonPropertyName("connectionStatus")]
    public string ConnectionStatus { get; set; }
    [JsonPropertyName("latestSessionId")]
    public Guid LatestSessionId { get; set; }
}
