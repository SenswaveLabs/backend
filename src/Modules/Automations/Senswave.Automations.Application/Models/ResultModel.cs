using Senswave.Automations.Domain.Entities;
using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Models;

public class ResultModel
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Type { get; set; } = string.Empty;
    public Guid? OperationId { get; set; }
    public string OperationName { get; set; } = string.Empty;
    public JsonObject Configuration { get; set; } = [];

    public static ResultModel ToDto(AutomationResult result, IDictionary<Guid, string> operationNames) => new()
    {
        Id = result.Id,
        Type = result.Type.ToString(),
        OperationId = result.OperationId,
        OperationName = result.OperationId is { } id && operationNames.TryGetValue(id, out var name) ? name : string.Empty,
        Configuration = result.Configuration
    };
}
