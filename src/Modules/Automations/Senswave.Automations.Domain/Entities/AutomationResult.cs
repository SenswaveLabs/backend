using System.ComponentModel.DataAnnotations;
using Senswave.Abstractions.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Entities;

public class AutomationResult: AuditableEntity
{
    public Automation Automation { get; set; }
    public Guid OperationId { get; set; }
    
    [MaxLength(2048)]
    public string ValueToSend { get; set; }
}
