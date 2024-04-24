using Senswave.Abstractions.Commands;
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Application.Homes.Features.PatchHome;

public class PatchHomeCommand: ICommand<Home>
{
    public Guid HomeId { get; set; } = Guid.Empty;

    public string OwnerId { get; set; } = string.Empty;
    
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public string Icon { get; set; } = string.Empty;
    
    // Location information
    public string Country { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;
    
    public string Street { get; set; }= string.Empty;
    
    public string HouseNumber { get; set; } = string.Empty;
    
    // Location Details
    public double Latitude { get; set; } = 0.0;

    public double Longitude { get; set; } = 0.0;
}