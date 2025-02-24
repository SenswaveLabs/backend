using Senswave.Homes.Api.Homes.Features.GetHome;

namespace Senswave.TestInfrastructure.TestSetup.Models.Homes;

public class GetHomeResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }
    
    [JsonPropertyName("dataSourceId")]
    public Guid? DataSourceId { get; init; }
    
    [JsonPropertyName("name")]
    public string Name { get; init; }
    
    [JsonPropertyName("icon")]
    public string Icon { get; init; }

    [JsonPropertyName("location")]
    public LocationTestDto Location { get; set; }
    
    [JsonPropertyName("rooms")]
    public ICollection<RoomDto> Rooms { get; set; }
}