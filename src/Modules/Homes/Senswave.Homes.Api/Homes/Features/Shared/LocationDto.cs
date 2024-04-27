namespace Senswave.Homes.Api.Homes.Features.Shared;

public record LocationDto
{
    public string Country { get; init; }
    public string City { get; init; }
    public string Street { get; init; }
    public string HouseNumber { get; init; }

    public double Longitude { get; init; }
    public double Latitude { get; init; }
}