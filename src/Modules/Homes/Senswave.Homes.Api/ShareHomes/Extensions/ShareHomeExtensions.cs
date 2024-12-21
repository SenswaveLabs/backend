using Senswave.Homes.Api.ShareHomes.Features.HomeSharings;
using Senswave.Homes.Api.ShareHomes.Features.PostHomeInvitation;
using Senswave.Homes.Application.ShareHomes.Features.HomeSharings;
using Senswave.Homes.Application.ShareHomes.Features.PostHomeInvitation;
using Senswave.Homes.Domain.ShareHomes.Extensions;

namespace Senswave.Homes.Api.ShareHomes.Extensions;

public static class ShareHomeExtensions
{
    public static PostHomeInvitationCommand ToCommand(this HomeInvitationDto invitationDto, Guid ownerId) => new()
    {
        OwnerId = ownerId,
        HomeId = invitationDto.HomeId,
        FriendEmail = invitationDto.FriendEmail,
        SharingType = invitationDto.SharingType.ToHomeSharingType()
    };

    public static HomeSharingListItem ToDto(this HomeSharingsModel model) => new()
    {
        SharingId = model.SharingId,
        SharingType = model.SharingType.FromHomeSharingType(),
        FriendEmail = model.FriendEmail
    };

    public static HomeSharingList ToResponse(this IList<HomeSharingsModel> models) => new()
    {
        Items = models.Select(x => x.ToDto())
                      .ToList()
    };
}
