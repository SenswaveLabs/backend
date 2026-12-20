using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Application.Features.UpdateAutomation;

public class UpdateAutomationCommand : ICommand
{
    public Guid AutomationId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;


    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;


    /// <summary>A non-empty list replaces all triggers of the automation.</summary>
    public IList<AutomationTrigger> Triggers = [];

    public IList<AutomationCondition> Conditions = [];

    public IList<AutomationResult> Results = [];
}
