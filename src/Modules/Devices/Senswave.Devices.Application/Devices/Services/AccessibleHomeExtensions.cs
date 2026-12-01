using Senswave.Integration.Homes.AccessibleHomes;

namespace Senswave.Devices.Application.Devices.Services;

public static class AccessibleHomeExtensions
{
    /// <summary>Access level of the user to the home itself (every accessible home is at least displayable).</summary>
    public static AccessLevel ToAccessLevel(this AccessibleHome home) => home switch
    {
        { IsOwner: true } => AccessLevel.Owner,
        { CanManage: true } => AccessLevel.Manage,
        _ => AccessLevel.Display
    };
}
