using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.HomesTests.PostHome;

public class PostHomeResponse
{
    [JsonPropertyName("id")] 
    public string Id { get; set; } = string.Empty;
}