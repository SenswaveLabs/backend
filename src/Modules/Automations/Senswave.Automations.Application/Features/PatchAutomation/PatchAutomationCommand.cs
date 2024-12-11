using Senswave.Abstractions.Commands;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Features.PatchAutomation;

public class PatchAutomationCommand : ICommand
{
    public Guid AutomationId { get; set; } = Guid.Empty;
    
    public Guid UserId { get; set; } = Guid.Empty;
    
    // Automation View
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; }= string.Empty;
    
    
    public ConditionConnector ConditionConnector { get; set; } = ConditionConnector.Null;
    // Conditions
    public IList<AutomationCondition> Conditions = [];
    
    // Results
    public IList<AutomationResult> Results = [];
}