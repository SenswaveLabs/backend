

using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Models;

public class HomeListDto
{
    [JsonPropertyName("items")]
    public HomeDto[] Homes { get; set; } = [];
}
