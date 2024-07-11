

using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.HomesTests.GetHomes;

public class HomeListDto
{
    [JsonPropertyName("items")]
    public HomeDto[] Homes { get; set; } = [];
}
