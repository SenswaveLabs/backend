using System.Text.Json.Nodes;

namespace Senswave.TestInfrastructure.TestSetup.Models.Automations;

public class PostResultItemRequest
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "Operation";

    [JsonPropertyName("operationId")]
    public Guid? OperationId { get; set; }

    [JsonPropertyName("configuration")]
    public JsonObject Configuration { get; set; } = [];
}
