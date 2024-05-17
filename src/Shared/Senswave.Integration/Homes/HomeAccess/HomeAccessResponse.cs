namespace Senswave.Integration.Homes.HomeAccess;

public record HomeAccessResponse
{
    public bool IsGranted { get; set; }
    public bool HasBroker { get; set; }
}
