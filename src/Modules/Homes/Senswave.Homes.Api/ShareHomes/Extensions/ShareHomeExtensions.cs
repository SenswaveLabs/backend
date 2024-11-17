using Senswave.Homes.Api.ShareHomes.Features.PostHomeInvitation;
using Senswave.Homes.Application.ShareHomes.Features.PostHomeInvitation;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Api.ShareHomes.Extensions;

public static class ShareHomeExtensions
{
    public static PostHomeInvitationCommand ToCommand(this HomeInvitationDto invitationDto, Guid ownerId) => new()
    {
        OwnerId = ownerId,
        HomeId = invitationDto.HomeId,
        FriendEmail = invitationDto.FriendEmail,
        SharingType = invitationDto.SharingType.ToSharingType()
    };

    public static HomeSharingType? ToSharingType(this string type) => type switch
    {
        "Manage" => HomeSharingType.Manage,
        "Get" => HomeSharingType.Get,
        _ => null
    };
}
