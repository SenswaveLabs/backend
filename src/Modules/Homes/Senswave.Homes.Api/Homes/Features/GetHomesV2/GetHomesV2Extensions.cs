using Senswave.Abstractions.Resulting;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Shared;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes.Features.GetHomesV2;

internal static class GetHomesV2Extensions
{
    public static GetHomesV2Response ToResponse(this Result<IEnumerable<GetHomeModel>> result, Guid userId) => new()
    {
        Items = result.Data.Select(x => x.ToDto(userId)).ToList()
    };

    public static HomeV2Dto ToDto(this GetHomeModel model, Guid userId)
    {
        var homeDto = new HomeV2Dto
        {
            Id = model.Home.Id,
            Name = model.Home.Name,
            Icon = model.Home.Icon,
            Permissions = new ManagementPermissionsDto
            {
                Manages = model.CanManage,
                Owns = model.Home.OwnerId == userId
            }
        };

        if (model.DataSource is not null)
        {
            homeDto.DataSource = new DataSourceDto
            {
                Id = model.DataSource.Id,
                Name = model.DataSource.Name,
                State = model.DataSource.State
            };
        }

        if (model.Home.Location is not null)
        {
            homeDto.Location = model.Home.Location.ToDto();
        }

        return homeDto;
    }
}
