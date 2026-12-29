using Senswave.Abstractions.Resulting;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Shared;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes.Features.GetHomeV2;

internal static class GetHomeV2Extensions
{
    public static GetHomeV2Response ToHomeV2Response(this Result<HomeV2Model> result, Guid userId)
    {
        var home = result.Data.Home;

        return new GetHomeV2Response
        {
            Id = home.Id,
            Name = home.Name,
            Icon = home.Icon,
            Permissions = new ManagementPermissionsDto
            {
                Manages = result.Data.CanManage,
                Owns = home.OwnerId == userId
            },
            DataSources = [.. result.Data.DataSources.Select(x => x.ToDto())],
            Location = home.Location?.ToDto() ?? new LocationDto(),
            Rooms = [.. home.Rooms.Select(x => x.ToDto())]
        };
    }
}
