namespace Senswave.DataSources.EndTests.Brokers.Brokers.PatchBroker;

internal class PatchBrokerRequest
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;


    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    [JsonPropertyName("clientName")]
    public string ClientName { get; set; } = string.Empty;
    [JsonPropertyName("port")]
    public short Port { get; set; }
    [JsonPropertyName("protocolVersion")]
    public string ProtocolVersion { get; set; } = string.Empty;
}
