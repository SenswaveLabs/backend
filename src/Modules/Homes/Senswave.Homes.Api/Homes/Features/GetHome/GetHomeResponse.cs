using Senswave.Homes.Api.Homes.Shared;

namespace Senswave.Homes.Api.Homes.Features.GetHome;

public class GetHomeResponse
{
    public Guid Id { get; init; }
    
    public Guid? DataSourceId { get; init; }
    
    public string Name { get; init; }
    
    public string Description { get; init; }
    
    public string Icon { get; init; }

    public LocationDto Location { get; set; }
    
    public ICollection<RoomDto> Rooms { get; set; }
}