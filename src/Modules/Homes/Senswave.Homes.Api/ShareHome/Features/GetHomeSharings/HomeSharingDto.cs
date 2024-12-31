namespace Senswave.Homes.Api.ShareHome.Features.GetHomeSharings;

public record HomeSharingDto
{
    public Guid SharingId { get; set; }

    public string FriendEmail { get; set; }

    public string SharingType { get; set; }
}
