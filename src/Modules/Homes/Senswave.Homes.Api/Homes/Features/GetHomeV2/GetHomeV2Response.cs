using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Shared;

namespace Senswave.Homes.Api.Homes.Features.GetHomeV2;

public class GetHomeV2Response
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Icon { get; set; } = string.Empty;

    public ManagementPermissionsDto Permissions { get; set; } = new();

    public ICollection<HomeDataSourceDto> DataSources { get; set; } = [];

    public LocationDto Location { get; set; } = new();

    public ICollection<RoomDto> Rooms { get; set; } = [];
}
