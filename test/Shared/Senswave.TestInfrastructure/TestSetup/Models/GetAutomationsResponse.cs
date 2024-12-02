namespace Senswave.TestInfrastructure.TestSetup.Models;

public class GetAutomationsResponse
{
    [JsonPropertyName("items")]
    public IList<IdResponse> Items { get; set; } = [];
}