namespace Senswave.TestInfrastructure.TestSetup.Models.Homes;

public class RoomDto
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
