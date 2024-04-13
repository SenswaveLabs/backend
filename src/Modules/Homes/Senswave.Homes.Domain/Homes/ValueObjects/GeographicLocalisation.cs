using Senswave.Abstractions.ValueObjects;

namespace Senswave.Homes.Domain.Homes.ValueObjects;

public class GeographicLocalisation: ValueObject
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}