using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Application.ShareHomes.Features.HomeSharings;

public class HomeSharingsModel
{
    public Guid SharingId { get; set; }

    public string FriendEmail { get; set; }

    public HomeSharingType SharingType { get; set; }
}