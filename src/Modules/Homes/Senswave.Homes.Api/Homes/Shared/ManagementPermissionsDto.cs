namespace Senswave.Homes.Api.Homes.Shared;

/// <summary>What the current user may do with a home.</summary>
public record ManagementPermissionsDto
{
    public bool Manages { get; init; }
    public bool Owns { get; init; }
}
