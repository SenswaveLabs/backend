using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Shared;

namespace Senswave.Homes.Api.Homes.Features.GetHomesV2;

public record HomeV2Dto
{
    public Guid Id { get; init; }

    public DataSourceDto? DataSource { get; set; }

    public string Name { get; init; } = string.Empty;

    public string Icon { get; init; } = string.Empty;

    public ManagementPermissionsDto Permissions { get; init; } = new();

    public LocationDto Location { get; set; } = new LocationDto();
}
