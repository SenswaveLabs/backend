using Senswave.Homes.Domain.Homes.Entities.Sharing;

namespace Senswave.Homes.Domain.Homes.Services;

public interface IHomeSharingService
{
    public string GeneratePassword();
    
    public bool IsInvitationValid(HomeSharingInvitation? invitation);
}