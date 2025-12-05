using Senswave.Integration.Shared;

namespace Senswave.Integration.Automations.Remove;

public record AutomationsRemoveRequest
{
    public Guid UserId { get; set; }
}
