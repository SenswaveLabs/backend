using ClassLibrary1.Homes.Features.Shared;

namespace ClassLibrary1.Homes.Features.GetHomes;

public record HomeListItemDto
{
    public Guid Id { get; init; }
    
    public string Name { get; init; }
    
    public string Description { get; init; }
    
    public string Icon { get; init; }

    public LocationDto Location { get; set; }

}