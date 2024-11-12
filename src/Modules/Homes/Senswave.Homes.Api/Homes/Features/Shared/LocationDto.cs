namespace Senswave.Homes.Api.Homes.Features.Shared;

public record LocationDto
{
    public double Longitude { get; init; }
    public double Latitude { get; init; }
}