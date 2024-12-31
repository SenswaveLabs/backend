using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Models;

public class ResultModel
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public string OperationName { get; set; } = string.Empty;

    public string ValueToSend { get; set; } = string.Empty;


    public static ResultModel ToDto(AutomationResult result, IDictionary<Guid, string> operationIdToOperationName)
        => new ResultModel
        {
            OperationId = result.OperationId,
            OperationName = operationIdToOperationName[result.OperationId],
            ValueToSend = result.ValueToSend
        };
}