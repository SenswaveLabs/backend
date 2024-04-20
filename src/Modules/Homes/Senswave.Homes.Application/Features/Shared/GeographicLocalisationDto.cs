namespace Senswave.Homes.Application.Features.Shared;

public record GeographicLocalisationDto
{
    public double Latitude { get; init; }
    public double Longitude{ get; init; }
};