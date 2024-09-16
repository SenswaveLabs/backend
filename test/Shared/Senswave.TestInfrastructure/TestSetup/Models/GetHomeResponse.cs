using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.Shared;

namespace Senswave.TestInfrastructure.TestSetup.Models;

public class GetHomeResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }
    
    [JsonPropertyName("defaultBrokerId")]
    public Guid DefaultBrokerId { get; init; }
    
    [JsonPropertyName("name")]
    public string Name { get; init; }
    
    [JsonPropertyName("description")]
    public string Description { get; init; }
    
    [JsonPropertyName("icon")]
    public string Icon { get; init; }

    [JsonPropertyName("location")]
    public LocationTestDto Location { get; set; }
    
    [JsonPropertyName("rooms")]
    public ICollection<RoomItemDto> Rooms { get; set; }
}