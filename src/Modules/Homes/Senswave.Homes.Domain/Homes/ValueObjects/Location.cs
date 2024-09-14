using Senswave.Homes.Domain.Homes.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Homes.Domain.Homes.ValueObjects;

public class Location 
{
    public Home Home { get; set; }

    [MaxLength(256)]
    public string Country { get; set; }

    [MaxLength(256)]
    public string City { get; set; }

    [MaxLength(256)]
    public string Street { get; set; }

    [MaxLength(256)]
    public string HouseNumber { get; set; }

    [Range(-90,90)]
    public double Latitude { get; set; }

    [Range(-180, 180)]
    public double Longitude { get; set; }
}