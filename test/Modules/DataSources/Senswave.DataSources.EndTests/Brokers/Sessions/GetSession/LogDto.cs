namespace Senswave.DataSources.EndTests.Brokers.Sessions.GetSession;

public class LogDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
    [JsonPropertyName("eventType")]
    public string EventType { get; set; }
    [JsonPropertyName("data")]
    public string Data { get; set; }
}
