using Senswave.Homes.Api.ShareHomes.Features.PostHomeInvitation;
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
}
