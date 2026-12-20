using Senswave.Automations.Domain.Entities;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Models;

public class ConditionModel
{
    public Guid Id { get; set; } = Guid.Empty;
    public Guid OperationId { get; set; } = Guid.Empty;
    public string OperationName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public JsonObject Configuration { get; set; } = [];

    public static ConditionModel ToDto(AutomationCondition condition, IDictionary<Guid, string> operationNames) => new()
    {
        Id = condition.Id,
        OperationId = condition.OperationId,
        OperationName = operationNames.TryGetValue(condition.OperationId, out var name) ? name : string.Empty,
        Type = condition.Type.ToString(),
        Configuration = condition.Configuration
    };
}
