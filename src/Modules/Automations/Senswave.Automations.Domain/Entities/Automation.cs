using Senswave.Abstractions.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Domain.Entities;

public class Automation : AuditableEntity
{
    public Guid HomeReferenceId { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;

    public bool IsEnabled { get; set; }

    public ConditionConnector ConditionsConnector { get; set; }
    public IList<AutomationCondition> Conditions { get; set; }
    public IList<AutomationResult> Results { get; set; }
}
