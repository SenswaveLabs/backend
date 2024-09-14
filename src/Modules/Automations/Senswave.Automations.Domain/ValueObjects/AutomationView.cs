using Senswave.Automations.Domain.Entities;
using Senswave.Shared.Consts;
using System.ComponentModel.DataAnnotations;

namespace Senswave.Automations.Domain.ValueObjects;

public class AutomationView
{
    public Automation Automation { get; set; }

    [Required]
    [MinLength(EntitiesConst.Names.MinLength)]
    [MaxLength(EntitiesConst.Names.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(EntitiesConst.Descriptions.MaxLength)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(EntitiesConst.Icons.NameLength)]
    public string Icon { get; set; } = string.Empty;
}
