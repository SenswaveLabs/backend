using System.ComponentModel.DataAnnotations;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.ValueObjects;

public class AutomationResult
{
    public Guid OperationId { get; set; }
    
    public AutomationResultType ResultType { get; set; }
    
    [MaxLength(2048)]
    public string ValueToSend { get; set; }
}
