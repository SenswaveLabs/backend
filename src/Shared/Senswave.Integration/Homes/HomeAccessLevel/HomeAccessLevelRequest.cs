namespace Senswave.Integration.Homes.HomeAccessLevel;

/// <summary>Asks Homes for the user's access level to one home.</summary>
public record HomeAccessLevelRequest
{
    public Guid UserId { get; init; }
    public Guid HomeId { get; init; }
}
