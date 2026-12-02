using Senswave.Abstractions.Access;

namespace Senswave.Integration.Homes.HomeAccessLevel;

public record HomeAccessLevelResponse
{
    /// <summary><see cref="AccessLevel.None"/> when the home does not exist or the user cannot access it.</summary>
    public AccessLevel Access { get; init; }
}
