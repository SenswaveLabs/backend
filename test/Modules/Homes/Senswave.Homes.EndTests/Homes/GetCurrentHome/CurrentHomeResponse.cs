using System.Text.Json.Serialization;

namespace Senswave.Homes.EndTests.Homes.GetCurrentHome;

public class CurrentHomeResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("dataSourceId")]
    public Guid? DataSourceId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("icon")]
    public string Icon { get; set; }
}
