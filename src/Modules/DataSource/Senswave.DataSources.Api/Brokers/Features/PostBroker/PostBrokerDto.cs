using System.Text.Json.Serialization;

namespace Senswave.DataSources.Api.Brokers.Features.PostBroker;

public record PostBrokerDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
    [JsonPropertyName("clientName")]
    public string ClientName { get; set; } = string.Empty;
    [JsonPropertyName("port")]
    public short Port { get; set; }
    [JsonPropertyName("Protocol")]
    public string Protocol { get; set; } = string.Empty;
}
