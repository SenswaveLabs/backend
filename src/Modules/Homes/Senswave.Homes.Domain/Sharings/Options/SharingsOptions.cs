namespace Senswave.Homes.Domain.Sharings.Options;

public class SharingsOptions
{
    public const string SectionName = $"{HomeModuleOptions.SectionName}:Sharings";

    public int ActiveInvitationsPerOwner { get; set; } = 10;

    public int InvitationExpiresInSeconds { get; set; } = 60 * 15; // 15 minutes
}
