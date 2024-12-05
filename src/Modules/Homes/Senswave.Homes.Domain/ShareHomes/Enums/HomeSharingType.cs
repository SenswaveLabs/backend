namespace Senswave.Homes.Domain.ShareHomes.Enums;

public enum HomeSharingType
{
    Invalid = -2,
    Empty = -1,

    Display = 1, // Get Endpoints
    Manage = 2 // Patch or Post Endpoints
}