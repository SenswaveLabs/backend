namespace Senswave.DataSources.EndTests.Brokers.Sessions.GetSession;

public class SessionDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.Empty;

    [JsonPropertyName("logs")]
    public IEnumerable<LogDto> Logs { get; set; } = [];
}
