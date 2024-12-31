namespace Senswave.Homes.Api.ShareHome.Features.CreateHomeInvitation;

public class CreateHomeInvitationRequest
{
    public Guid HomeId { get; set; }
    public string FriendEmail { get; set; } = string.Empty;

    public string SharingType { get; set; } = string.Empty;
}