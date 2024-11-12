using Senswave.Homes.Domain.ShareHomes.Entities;

namespace Senswave.Homes.Domain.ShareHomes.Services;

public interface IPasswordGeneratorService
{
    public string GeneratePassword();

    public bool IsInvitationValid(HomeSharingInvitation? invitation);
}