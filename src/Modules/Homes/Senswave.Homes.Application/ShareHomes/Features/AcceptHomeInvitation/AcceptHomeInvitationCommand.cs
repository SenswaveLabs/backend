using Senswave.Abstractions.Commands;

namespace Senswave.Homes.Application.ShareHomes.Features.AcceptHomeInvitation;

public class AcceptHomeInvitationCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;

    public string Password { get; set; } = string.Empty;
}