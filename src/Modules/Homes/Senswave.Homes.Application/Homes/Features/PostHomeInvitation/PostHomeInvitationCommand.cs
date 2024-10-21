using Senswave.Abstractions.Commands;
using Senswave.Homes.Domain.Homes.Entities.Sharing;

namespace Senswave.Homes.Application.Homes.Features.PostHomeInvitation;

public class PostHomeInvitationCommand : ICommand<HomeSharingInvitation>
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public string FriendEmail { get; set; } = string.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;

    public HomeSharingType? SharingType = null;
}