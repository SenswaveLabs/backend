using Senswave.Abstractions.Resulting;
using Senswave.Homes.Api.Homes.Shared;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes.Features.GetHomesV2;

internal static class GetHomesV2Extensions
{
    public static GetHomesV2Response ToResponse(this Result<IEnumerable<HomeV2Model>> result) => new()
    {
        Items = result.Data.Select(x => x.ToDto()).ToList()
    };

    public static HomeV2Dto ToDto(this HomeV2Model model)
    {
        var homeDto = new HomeV2Dto
        {
            Id = model.Home.Id,
            Name = model.Home.Name,
            Icon = model.Home.Icon,
            Permissions = model.Access.ToManagementPermissionsDto(),
            DataSources = [.. model.DataSources.Select(x => x.ToDto())]
        };

        if (model.Home.Location is not null)
        {
            homeDto.Location = model.Home.Location.ToDto();
        }

        return homeDto;
    }
}
