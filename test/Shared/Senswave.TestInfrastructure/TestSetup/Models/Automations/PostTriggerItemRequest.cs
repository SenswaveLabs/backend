using System.Text.Json.Nodes;

namespace Senswave.TestInfrastructure.TestSetup.Models.Automations;

public class PostTriggerItemRequest
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "Operation";

    [JsonPropertyName("operationId")]
    public Guid OperationId { get; set; } = Guid.Empty;

    [JsonPropertyName("configuration")]
    public JsonObject Configuration { get; set; } = [];

    /// <summary>
    /// One trigger on each operation that the conditions check, or on the first result operation
    /// when there are no conditions. Used by helpers whose callers do not choose triggers.
    /// </summary>
    public static IList<PostTriggerItemRequest> For(
        IEnumerable<PostConditionItemRequest> conditions,
        IEnumerable<PostResultItemRequest> results)
    {
        var operations = conditions.Select(x => x.OperationId).Distinct().ToList();

        if (operations.Count == 0)
            operations = results.Where(x => x.OperationId.HasValue).Select(x => x.OperationId!.Value).Take(1).ToList();

        return operations.Select(operationId => new PostTriggerItemRequest { OperationId = operationId }).ToList();
    }
}
