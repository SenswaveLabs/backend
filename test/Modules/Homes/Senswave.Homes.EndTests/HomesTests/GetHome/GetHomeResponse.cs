using System;
using System.Text.Json.Serialization;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.Shared;

namespace Senswave.Homes.EndTests.HomesTests.GetHome;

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
    public LocationDto Location { get; set; }
    
    [JsonPropertyName("rooms")]
    public ICollection<RoomItemDto> Rooms { get; set; }
}