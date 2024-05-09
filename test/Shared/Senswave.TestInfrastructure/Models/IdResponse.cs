namespace Senswave.TestInfrastructure.Models;

public class IdResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}
