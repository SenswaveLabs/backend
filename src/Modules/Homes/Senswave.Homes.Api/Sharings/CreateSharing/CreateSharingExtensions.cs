using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.Sharings.Features.CreateSharing;
using Senswave.Homes.Domain.Sharings.Entities;
using Senswave.Homes.Domain.Sharings.Extensions;

namespace Senswave.Homes.Api.ShareHome.CreateSharing;

internal static class CreateSharingExtensions
{
    public static CreateSharingCommand ToCommand(this CreateSharingRequest invitationDto, Guid ownerId) => new()
    {
        OwnerId = ownerId,
        HomeId = invitationDto.HomeId,
        FriendEmail = invitationDto.FriendEmail,
        SharingType = invitationDto.SharingType.ToHomeSharingType()
    };

    public static HomeSharingCreatedResponse ToResponse(this Result<HomeSharingInvitation> result) => new()
    {
        Password = result.Data.Password,
        CreatedUtc = result.Data.CreatedAtUtc,
        InvitationId = result.Data.Id
    };
}
