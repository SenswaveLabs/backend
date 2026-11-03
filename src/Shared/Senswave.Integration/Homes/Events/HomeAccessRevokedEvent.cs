namespace Senswave.Integration.Homes.Events;

/// <summary>
/// Published after a user loses access to a home. Consumers must enforce the
/// revocation server-side; a client-side notification alone is not sufficient.
/// </summary>
public record HomeAccessRevokedEvent
{
    public Guid HomeId { get; init; }
    public Guid UserId { get; init; }
    public bool HomeDeleted { get; init; }
}
