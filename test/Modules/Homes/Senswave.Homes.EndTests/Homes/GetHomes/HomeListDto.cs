

using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Homes.GetHomes;

public class HomeListDto
{
    [JsonPropertyName("items")]
    public HomeDto[] Homes { get; set; } = [];
}
