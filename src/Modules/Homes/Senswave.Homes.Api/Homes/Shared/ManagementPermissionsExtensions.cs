using Senswave.Abstractions.Access;

namespace Senswave.Homes.Api.Homes.Shared;

internal static class ManagementPermissionsExtensions
{
    public static ManagementPermissionsDto ToManagementPermissionsDto(this AccessLevel access) => new()
    {
        Manages = access.CanManage(),
        Owns = access.IsOwner()
    };
}
