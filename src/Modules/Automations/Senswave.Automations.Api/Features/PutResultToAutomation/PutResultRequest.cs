using System.Text.Json.Nodes;

namespace Senswave.Automations.Api.Features.PutResultToAutomation;

public class PutResultRequest
{
    // Operation
    public string Type { get; set; } = string.Empty;

    public Guid? OperationId { get; set; }

    public JsonObject Configuration { get; set; } = [];
}
