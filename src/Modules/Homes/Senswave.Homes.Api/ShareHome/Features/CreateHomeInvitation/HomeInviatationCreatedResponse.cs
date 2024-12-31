namespace Senswave.Homes.Api.ShareHome.Features.CreateHomeInvitation;

public class HomeInviatationCreatedResponse
{
    public Guid InvitationId { get; set; }
    public string Password { get; set; }

    public DateTime CreatedUtc { get; set; }
}