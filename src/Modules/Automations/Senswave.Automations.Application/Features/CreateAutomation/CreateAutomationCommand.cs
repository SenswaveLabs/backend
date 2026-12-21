using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Application.Features.CreateAutomation;

public class CreateAutomationCommand : ICommand<Automation>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = true;

    public IList<AutomationTrigger> Triggers = [];

    public IList<AutomationCondition> Conditions = [];

    public IList<AutomationResult> Results = [];
}
