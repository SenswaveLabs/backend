using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.HomesTests.GetHomes;

public class HomeDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}
