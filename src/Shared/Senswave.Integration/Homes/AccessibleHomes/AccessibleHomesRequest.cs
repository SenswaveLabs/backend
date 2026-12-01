namespace Senswave.Integration.Homes.AccessibleHomes;

public record AccessibleHomesRequest
{
    public Guid UserId { get; init; }

    /// <summary>When set, only this home is returned (if the user can access it).</summary>
    public Guid? HomeId { get; init; }
}
