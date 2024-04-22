using ClassLibrary1.Homes.Features.PostHome;
using Senswave.Homes.Domain.Homes.Entities;
using Senswave.Homes.Domain.Homes.ValueObjects;
using Senswave.Homes.EndTests.HomesTests.PostHome;
using Senswave.TestInfrastructure;
using Senswave.TestInfrastructure.Extensions;

namespace Senswave.Homes.EndTests;

public static class BaseHomeCreator
{
    public static Home CreateHome(String UserId)
    {
        return new Home
        {
            OwnerId = UserId,
            Name = "Test Home",
            Description = "Home for testing purpose",
            Icon = "icon-url",
            
            // In the future may be added by user 
            DefaultBrokerId = System.Guid.Empty, 
            
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }

    public static Location CreateLocation(Home home, double Latitude, double Longitude)
    {
        return new Location
        {
            Country = "Sri Lanka",
            City = "Sri Dźajawardanapura Kotte",
            Street = "St. Street",
            HouseNumber = "88",

            GeographicLocalisation = new GeographicLocalisation
            {
                Latitude = Latitude,
                Longitude = Longitude
            },

            Home = home,
            HomeId = home.Id,

            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };
    }
}