namespace Senswave.Homes.Application.Features.PostHome;

public class PostHomeDto
{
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