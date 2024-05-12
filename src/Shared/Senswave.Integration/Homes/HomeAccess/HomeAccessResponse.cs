namespace Senswave.Integration.Homes.Access;

public record HomeAccessResponse
{
    public bool IsGranted { get; set; }
    public bool HasBroker { get; set; }
}
