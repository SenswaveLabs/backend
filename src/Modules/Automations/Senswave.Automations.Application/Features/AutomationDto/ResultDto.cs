using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Features.AutomationDto;

public class ResultDto
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public string OperationName { get; set; } = string.Empty;

    public string ValueToSend { get; set; } = string.Empty;
    
    
    public static ResultDto ToDto(AutomationResult result, IDictionary<Guid, string> operationIdToOperationName)
        => new ResultDto
        {
            OperationId = result.OperationId,
            OperationName = operationIdToOperationName[result.OperationId],
            ValueToSend = result.ValueToSend
        };
}