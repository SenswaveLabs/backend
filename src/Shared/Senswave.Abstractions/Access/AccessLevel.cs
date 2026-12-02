namespace Senswave.Abstractions.Access;

/// <summary>
/// What a user may do with a resource (home, device, widget, dashboard).
/// Levels are ordered: every level includes all the levels below it.
/// </summary>
public enum AccessLevel
{
    None = 0,
    Display = 1,
    Act = 2,
    Manage = 3,
    Owner = 4
}

public static class AccessLevelExtensions
{
    public static bool CanDisplay(this AccessLevel level) => level >= AccessLevel.Display;

    public static bool CanAct(this AccessLevel level) => level >= AccessLevel.Act;

    public static bool CanManage(this AccessLevel level) => level >= AccessLevel.Manage;

    public static bool IsOwner(this AccessLevel level) => level == AccessLevel.Owner;
}
