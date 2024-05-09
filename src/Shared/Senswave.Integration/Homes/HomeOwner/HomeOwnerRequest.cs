namespace Senswave.Integration.Homes.HomeOwner;

/*
 * Message used for checking if the home belongs to declared owner
 It is used in: POST Device method to check if the user is not malicious one.
 */
public record HomeOwnerRequest
{
    public Guid HomeId { get; set; } = Guid.Empty;

    public Guid OwnerId { get; set; } = Guid.Empty;
}