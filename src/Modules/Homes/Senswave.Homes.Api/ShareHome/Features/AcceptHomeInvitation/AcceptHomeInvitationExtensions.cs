using Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;

namespace Senswave.Homes.Api.ShareHome.Features.AcceptHomeInvitation;

internal static class AcceptHomeInvitationExtensions
{
    internal static AcceptHomeInvitationCommand ToCommand(this AcceptHomeInvitationRequest request, Guid userId) => new()
    {
        UserId = userId,
        Password = request.Password
    };
}
