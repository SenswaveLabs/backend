namespace Senswave.DataSources.EndTests.ConnectionTests.ConnectionStatus;

public class ConnectionStatusResponse
{
    [JsonPropertyName("connectionStatus")]
    public string ConnectionStatus { get; set; }
}
