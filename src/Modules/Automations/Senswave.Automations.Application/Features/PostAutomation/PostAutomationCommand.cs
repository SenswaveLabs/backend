using Senswave.Abstractions.Commands;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Features.PostAutomation;

public class PostAutomationCommand : ICommand<Guid>
{
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid HomeId { get; set; } = Guid.Empty;

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; }= string.Empty;

    public bool IsEnabled { get; set; } = true;

    public AutomationConditionConnector ConditionConnector { get; set; } = AutomationConditionConnector.Invalid;

    public IList<AutomationCondition> Conditions = [];
    
    public IList<AutomationResult> Results = [];
}