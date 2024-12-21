using Senswave.Abstractions.Commands;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Features.PatchAutomation;

public class PatchAutomationCommand : ICommand
{
    public Guid AutomationId { get; set; } = Guid.Empty;
    public Guid UserId { get; set; } = Guid.Empty;
    

    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; }= string.Empty;
    
    
    public AutomationConditionConnector ConditionConnector { get; set; } = AutomationConditionConnector.Empty;

    public IList<AutomationCondition> Conditions = [];
    
    public IList<AutomationResult> Results = [];
}