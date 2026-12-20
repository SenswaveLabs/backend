namespace Senswave.Automations.Application.Features.DeleteTrigger;

public class DeleteTriggerCommand : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid TriggerId { get; set; } = Guid.Empty;
}
