namespace Senswave.Homes.Api.Homes.Features.PostHome;

public class PostHomeDto
{
    public Guid? DataSourceId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    // Location Details
    public double Latitude { get; set; } = 0.0;

    public double Longitude { get; set; } = 0.0;
}