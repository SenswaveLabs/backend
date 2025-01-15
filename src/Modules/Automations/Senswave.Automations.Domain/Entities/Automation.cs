using Senswave.Abstractions.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;
using Senswave.Shared.Entities;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Automations.Domain.Entities;

public class Automation : AuditableEntity
{
    public Guid HomesReferenceId { get; set; } = Guid.Empty;

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(EntitiesConst.Icons.NameLength)]
    public string Icon { get; set; } = string.Empty;

    public bool IsEnabled { get; set; } = true;

    public AutomationConditionConnector ConditionsConnector { get; set; }
    public IList<AutomationCondition> Conditions { get; set; }
    public IList<AutomationResult> Results { get; set; }
}
