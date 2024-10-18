using Senswave.Users.Domain.Enums;

namespace Senswave.Users.Domain.Extensions;

public static class ThemeExtensions
{
    public static string ToThemeString(this Theme theme)
        => theme switch
        {
            Theme.Light => "light",
            Theme.Dark => "dark",
            Theme.Default => "default",
            _ => throw new ArgumentOutOfRangeException(nameof(theme), theme, null)
        };

    public static Theme ToThemeEnum(this string theme)
        => theme switch
        {
            "light" => Theme.Light,
            "dark" => Theme.Dark,
            "default" => Theme.Default,
            "" => Theme.Empty,
            _ => Theme.Invalid
        };
}
