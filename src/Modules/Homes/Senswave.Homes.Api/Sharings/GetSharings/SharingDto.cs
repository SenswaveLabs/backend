namespace Senswave.Homes.Api.ShareHome.GetSharings;

public record SharingDto
{
    public Guid SharingId { get; set; }

    public string FriendEmail { get; set; }

    public string SharingType { get; set; }
}
