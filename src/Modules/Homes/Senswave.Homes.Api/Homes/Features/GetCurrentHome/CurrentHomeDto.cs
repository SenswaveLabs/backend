namespace Senswave.Homes.Api.Homes.Features.GetHome;

public class CurrentHomeDto
{
    public Guid Id { get; init; }
    
    public Guid DefaultBrokerId { get; init; }
    
    public string Name { get; init; }
    
    public string Icon { get; init; }
}