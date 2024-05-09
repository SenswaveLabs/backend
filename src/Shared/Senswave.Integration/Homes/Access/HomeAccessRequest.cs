namespace Senswave.Integration.Homes.AccessGranted;

public record HomeAccessRequest
{
    public Guid UserId { get; set; }
    public Guid HomeId {  get; set; }
}
