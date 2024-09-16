using Senswave.Homes.Api.Homes.Features.Shared;

namespace Senswave.Homes.Api.Homes.Features.GetHome;

public class HomeDto
{
    public Guid Id { get; init; }
    
    public Guid DefaultBrokerId { get; init; }
    
    public string Name { get; init; }
    
    public string Description { get; init; }
    
    public string Icon { get; init; }

    public LocationDto Location { get; set; }
    
    public ICollection<RoomItemDto> Rooms { get; set; }
}