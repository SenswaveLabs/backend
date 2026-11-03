using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Shared;

namespace Senswave.Homes.Api.Homes.Features.GetHomesV2;

public record HomeV2Dto
{
    public Guid Id { get; init; }

    public DataSourceDto? DataSource { get; set; }

    public string Name { get; init; } = string.Empty;

    public string Icon { get; init; } = string.Empty;

    public bool IsOwner { get; init; }

    public bool CanManage { get; init; }

    public LocationDto Location { get; set; } = new LocationDto();
}
