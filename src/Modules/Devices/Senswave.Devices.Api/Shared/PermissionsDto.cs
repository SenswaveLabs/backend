namespace Senswave.Devices.Api.Shared;

/// <summary>What the current user may do with a device (or with the device a page belongs to).</summary>
public sealed class PermissionsDto
{
    public bool Acts { get; init; }
    public bool Manages { get; init; }
    public bool Owns { get; init; }
}

/// <summary>Manage/own permissions, used where acting does not apply (homes, dashboards, device list items).</summary>
public sealed class ManagementPermissionsDto
{
    public bool Manages { get; init; }
    public bool Owns { get; init; }
}

/// <summary>Maps the domain <see cref="AccessLevel"/> to the API permission objects.</summary>
public static class PermissionsDtoExtensions
{
    public static PermissionsDto ToPermissionsDto(this AccessLevel access) => new()
    {
        Acts = access.CanAct(),
        Manages = access.CanManage(),
        Owns = access.IsOwner()
    };

    public static ManagementPermissionsDto ToManagementPermissionsDto(this AccessLevel access) => new()
    {
        Manages = access.CanManage(),
        Owns = access.IsOwner()
    };
}

/// <summary>Page-level permissions of a list response.</summary>
public sealed class ListPermissionsDto
{
    public bool Creates { get; init; }
}
