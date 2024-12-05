using Senswave.Homes.Domain.ShareHomes.Enums;

namespace Senswave.Homes.Domain.ShareHomes.Extensions;

public static class HomeSharingTypeExtensions
{
    public static HomeSharingType ToHomeSharingType(this string type) => type switch
    {
        "Manage" => HomeSharingType.Manage,
        "Display" => HomeSharingType.Display,
        "" => HomeSharingType.Empty,
        _ => HomeSharingType.Invalid
    };
}
