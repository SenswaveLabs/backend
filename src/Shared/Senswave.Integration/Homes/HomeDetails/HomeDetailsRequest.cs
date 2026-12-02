namespace Senswave.Integration.Homes.HomeDetails;

/// <summary>Asks Homes for one home's display details. Does not check the user's access; the caller does that first.</summary>
public record HomeDetailsRequest
{
    public Guid HomeId { get; init; }
}
