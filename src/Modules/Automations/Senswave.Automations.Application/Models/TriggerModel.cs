using Senswave.Automations.Domain.Entities;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Models;

public class TriggerModel
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Type { get; set; } = string.Empty;
    public Guid? OperationId { get; set; }
    public string OperationName { get; set; } = string.Empty;
    public JsonObject Configuration { get; set; } = [];

    public static TriggerModel ToDto(AutomationTrigger trigger, IDictionary<Guid, string> operationNames) => new()
    {
        Id = trigger.Id,
        Type = trigger.Type.ToString(),
        OperationId = trigger.OperationId,
        OperationName = trigger.OperationId is { } id && operationNames.TryGetValue(id, out var name) ? name : string.Empty,
        Configuration = trigger.Configuration
    };
}
