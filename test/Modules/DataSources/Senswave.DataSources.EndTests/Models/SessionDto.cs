namespace Senswave.DataSources.EndTests.Models;

public class SessionDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.Empty;

    [JsonPropertyName("logs")]
    public IEnumerable<LogDto> Logs { get; set; } = [];
}
