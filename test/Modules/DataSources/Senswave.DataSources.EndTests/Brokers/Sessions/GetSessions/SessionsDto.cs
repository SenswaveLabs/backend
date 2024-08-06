namespace Senswave.DataSources.EndTests.Brokers.Sessions.GetSessions;

public class SessionsDto
{
    [JsonPropertyName("items")]
    public IEnumerable<SessionsListItemDto> Items { get; set; } = [];
}
