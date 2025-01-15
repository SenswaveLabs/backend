using Senswave.Abstractions.Commands;
using Senswave.Homes.Domain.Sharings.Entities;
using Senswave.Homes.Domain.Sharings.Enums;

namespace Senswave.Homes.Application.Sharings.Features.CreateSharing;

public class CreateSharingCommand : ICommand<HomeSharingInvitation>
{
    public Guid OwnerId { get; set; } = Guid.Empty;

    public string FriendEmail { get; set; } = string.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;

    public HomeSharingType SharingType { get; set; }
}