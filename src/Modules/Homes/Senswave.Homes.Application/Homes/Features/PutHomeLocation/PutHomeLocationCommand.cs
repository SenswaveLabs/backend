using Senswave.Abstractions.Commands;

namespace Senswave.Homes.Application.Homes.Features.PutHomeLocation;

public class PutHomeLocationCommand : ICommand
{
    public Guid HomeId { get; set; } = Guid.Empty;
    public Guid OwnerId { get; set; } = Guid.Empty;

    public double Longitude { get; set; } = 0.0;
    public double Latitude { get; set; } = 0.0;
}