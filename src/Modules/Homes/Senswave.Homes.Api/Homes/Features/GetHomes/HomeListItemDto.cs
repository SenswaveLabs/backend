using Senswave.Homes.Api.Homes.Features.Shared;

namespace Senswave.Homes.Api.Homes.Features.GetHomes;

public record HomeListItemDto
{
    public Guid Id { get; init; }

    public Guid? DataSourceId { get; init; }

    public string Name { get; init; }

    public string Description { get; init; }

    public string Icon { get; init; }

    public bool IsOwner { get; init; }

    public LocationDto Location { get; set; }
}