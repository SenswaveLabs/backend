using Senswave.Homes.Domain.Homes.Entities.Sharing;

namespace Senswave.Homes.Application.Homes.Features.GetHomeSharing;

public class HomeSharingDto
{
    public Guid SharingId { get; set; }
    
    public string FriendEmail { get; set; }
    
    public string SharingType { get; set; }
}