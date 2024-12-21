namespace Senswave.Homes.Api.ShareHomes.Features.HomeSharings;

public record HomeSharingListItem
{
    public Guid SharingId { get; set; }

    public string FriendEmail { get; set; }

    public string SharingType { get; set; }
}
