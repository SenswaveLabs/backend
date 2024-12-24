namespace Senswave.DataSources.EndTests.Models;

public class GetClientResponse
{
    [JsonPropertyName("connectionStatus")]
    public string ConnectionStatus { get; set; }
    [JsonPropertyName("latestSessionId")]
    public Guid LatestSessionId { get; set; }
}
