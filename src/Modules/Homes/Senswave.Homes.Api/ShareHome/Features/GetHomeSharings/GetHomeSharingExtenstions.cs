using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.ShareHomes.Features.GetHomeSharings;
using Senswave.Homes.Domain.ShareHomes.Extensions;

namespace Senswave.Homes.Api.ShareHome.Features.GetHomeSharings;

internal static class GetHomeSharingExtenstions
{
    internal static GetHomeShraingsResponse ToResponse(this Result<IList<HomeSharingModel>> result) => new()
    {
        Items = result.Data
                .Select(x => x.ToDto())
                .ToList()
    };

    public static HomeSharingDto ToDto(this HomeSharingModel model) => new()
    {
        SharingId = model.SharingId,
        SharingType = model.SharingType.FromHomeSharingType(),
        FriendEmail = model.FriendEmail
    };
}
