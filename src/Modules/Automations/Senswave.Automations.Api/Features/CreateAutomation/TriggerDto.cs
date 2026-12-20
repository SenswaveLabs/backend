using System.Text.Json.Nodes;

namespace Senswave.Automations.Api.Features.CreateAutomation;

public class TriggerDto
{
    // Operation
    public string Type { get; set; } = string.Empty;

    public Guid OperationId { get; set; } = Guid.Empty;

    public JsonObject Configuration { get; set; } = [];
}
