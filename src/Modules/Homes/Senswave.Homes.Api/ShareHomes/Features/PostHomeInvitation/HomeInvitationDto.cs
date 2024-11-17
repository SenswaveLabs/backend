namespace Senswave.Homes.Api.ShareHomes.Features.PostHomeInvitation;

public class HomeInvitationDto
{
    public Guid HomeId { get; set; } 
    public string FriendEmail { get; set; } = string.Empty;

    public string SharingType { get; set; } = string.Empty;
}