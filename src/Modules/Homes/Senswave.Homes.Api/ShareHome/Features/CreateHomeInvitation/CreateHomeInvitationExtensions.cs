using Senswave.Abstractions.Resulting;
using Senswave.Homes.Application.ShareHomes.Features.CreateHomeInvitation;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Extensions;

namespace Senswave.Homes.Api.ShareHome.Features.CreateHomeInvitation;

internal static class CreateHomeInvitationExtensions
{
    public static CreateHomeInvitationCommand ToCommand(this CreateHomeInvitationRequest invitationDto, Guid ownerId) => new()
    {
        OwnerId = ownerId,
        HomeId = invitationDto.HomeId,
        FriendEmail = invitationDto.FriendEmail,
        SharingType = invitationDto.SharingType.ToHomeSharingType()
    };

    public static HomeInviatationCreatedResponse ToResponse(this Result<HomeSharingInvitation> result) => new()
    {
        Password = result.Data.Password,
        CreatedUtc = result.Data.CreatedAtUtc,
        InvitationId = result.Data.Id
    };
}
