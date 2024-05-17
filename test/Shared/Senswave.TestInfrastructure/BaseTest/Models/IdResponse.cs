namespace Senswave.TestInfrastructure.BaseTest.Models;

public class IdResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }
}
