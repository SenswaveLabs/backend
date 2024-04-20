using System.Windows.Input;
using Senswave.Abstractions.Commands;
using Senswave.Homes.Domain.Homes.Entities;

namespace Senswave.Homes.Application.Homes.Features.PostHome;

/*
 Command for Creating new Home
 There is no DefaultBrokerId (it may be added to the Home by PUT endpoints)
 TODO: Discuss this payload with front-end.
 */
public class PostHomeCommand: ICommand<Home>
{
    public string Name { get; set; } = string.Empty;

    public string OwnerId { get; set; } = string.Empty;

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