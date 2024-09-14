using Senswave.Abstractions.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Automations.Domain.Entities;

public class Automation : AuditableEntity
{
    public Guid HomesReferenceId { get; set; } = Guid.Empty;

    public bool IsEnabled { get; set; }

    [Required]
    public AutomationView View { get; set; }

    public ConditionConnector ConditionsConnector { get; set; }
    public IList<AutomationCondition> Conditions { get; set; }
    public IList<AutomationResult> Results { get; set; }
}
