using System.ComponentModel.DataAnnotations;
using Senswave.Automations.Domain.Enums;
using System.Text.Json;

namespace Senswave.Automations.Domain.ValueObjects;

public class AutomationResult
{
    public Guid OperationId { get; set; }
    
    // TODO: Consider removing it
    public ResultType ResultType { get; set; }
    
    [MaxLength(2048)]
    public string ValueToSend { get; set; }
}
