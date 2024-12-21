namespace Senswave.TestInfrastructure.TestSetup.Models;

public class HomeSharingResponse
{
    [JsonPropertyName("items")]
    public List<HomeSharingDto> Items { get; set; } = [];
}
