namespace Senswave.Homes.Application.Features.Shared;

public record LocationDto
{
    public Guid Id { get; init; }
    public string Country { get; init; }
    public string City { get; init; }
    public string Street { get; init; }
    public string HouseNumber { get; init; }
    
    public GeographicLocalisationDto GeographicLocalisation { get; init; }
}