namespace Senswave.Integration.Automations.Remove;

/// <summary>
/// Asks Automations to delete every automation of one home. Sent before the home is deleted.
/// </summary>
public record HomeAutomationsRemoveRequest
{
    public Guid HomeId { get; init; } = Guid.Empty;
}
