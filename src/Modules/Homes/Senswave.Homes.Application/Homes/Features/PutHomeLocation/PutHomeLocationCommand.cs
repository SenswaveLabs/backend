using Senswave.Abstractions.Commands;

namespace Senswave.Homes.Application.Homes.Features.PutHomeLocation;

public class PutHomeLocationCommand: ICommand
{
    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid OwnerId { get; set; } = Guid.Empty;
    public string Country { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;

    public double Longitude { get; set; } = 0.0;
    public double Latitude { get; set; } = 0.0;
}