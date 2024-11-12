namespace Senswave.Homes.Api.ShareHomes.Features.PostHomeInvitation;

public class PasswordDto
{
    public Guid InvitationId { get; set; }
    public string Password { get; set; }

    public DateTime CreatedUtc { get; set; }
}