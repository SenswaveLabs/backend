using Senswave.Homes.Api.Homes.Shared;

namespace Senswave.Homes.Api.Homes.Features.GetCurrentHome;

public class GetCurrentHomeResponse
{
    public Guid Id { get; init; }

    public Guid? DataSourceId { get; init; }

    public string Name { get; init; }

    public string Icon { get; init; }

    public bool IsOwner { get; init; }

    public LocationDto Location { get; set; }
}