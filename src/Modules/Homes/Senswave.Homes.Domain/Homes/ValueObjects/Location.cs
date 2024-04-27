using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Domain.Homes.ValueObjects;

public class Location 
{
    public Home Home { get; set; }

    public string Country { get; set; }
    
    public string City { get; set; }
    
    public string Street { get; set; }
    
    public string HouseNumber { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }
}