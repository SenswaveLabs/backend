using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.HomesTests.PutHomeBroker;

public class PostBrokerResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.Empty;
}