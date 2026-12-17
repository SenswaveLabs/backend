using Senswave.Automations.Domain.Entities;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Models;

public class ResultModel
{
    public Guid Id { get; set; } = Guid.Empty;
    public Guid OperationId { get; set; } = Guid.Empty;

    public string OperationName { get; set; } = string.Empty;

    public bool OperationMissing { get; set; }

    public JsonValue ValueToSend { get; set; } = JsonValue.Create(string.Empty);


    public static ResultModel ToDto(AutomationResult result, IDictionary<Guid, string> operationIdToOperationName)
    {
        var operationExists = operationIdToOperationName.TryGetValue(result.OperationId, out var operationName);

        return new()
        {
            Id = result.Id,
            OperationId = result.OperationId,
            OperationName = operationExists ? operationName! : string.Empty,
            OperationMissing = !operationExists,
            ValueToSend = result.ValueToSend
        };
    }
}
