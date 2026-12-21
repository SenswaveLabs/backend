namespace Senswave.Automations.Application.Features.DisplayAutomations;

public class DisplayAutomationsQuery : IQuery<Models.AutomationListModel>
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid HomeId { get; set; } = Guid.Empty;
}
