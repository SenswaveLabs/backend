using Senswave.Abstractions.Commands;
using Senswave.Homes.Domain.ShareHomes.Entities;
using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Application.ShareHomes.Features.CreateHomeInvitation;

public class CreateHomeInvitationCommand : ICommand<HomeSharingInvitation>
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public string FriendEmail { get; set; } = string.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;

    public HomeSharingType SharingType { get; set; }
}