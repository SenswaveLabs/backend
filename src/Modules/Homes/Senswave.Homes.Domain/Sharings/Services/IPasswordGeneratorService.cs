using Senswave.Homes.Domain.Sharings.Entities;

namespace Senswave.Homes.Domain.Sharings.Services;

public interface IPasswordGeneratorService
{
    public string GeneratePassword();

    public bool IsInvitationValid(HomeSharingInvitation? invitation);
}