namespace Senswave.Integration.Automations.RemoveHomeAutomations;

public record RemoveHomeAutomationsRequest
{
    public Guid HomeId { get; init; }
}
