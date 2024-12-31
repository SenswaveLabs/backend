using System.Text.Json.Nodes;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.ValueObjects;

namespace Senswave.Automations.Application.Models;

public class ConditionModel
{
    public Guid OperationId { get; set; } = Guid.Empty;
    public string OperationName { get; set; } = string.Empty;

    public string ConditionType { get; set; } = string.Empty;
    public JsonObject ConditionConfiguration { get; set; }


    public static ConditionModel ToDto(AutomationCondition condition, IDictionary<Guid, string> operationIdToOperationName) => new()
    {
        OperationId = condition.OperationId,
        OperationName = operationIdToOperationName[condition.OperationId],
        ConditionType = condition.ConditionType.ToString(),
        ConditionConfiguration = (JsonObject)JsonNode.Parse(condition.ConditionConfiguration.RootElement.GetRawText())!
    };
}