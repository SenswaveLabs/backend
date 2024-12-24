namespace Senswave.DataSources.EndTests.Models;

public class SessionsDto
{
    [JsonPropertyName("items")]
    public IEnumerable<SessionsListItemDto> Items { get; set; } = [];
}
