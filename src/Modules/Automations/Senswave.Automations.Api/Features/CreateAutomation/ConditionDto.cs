using System.Text.Json.Nodes;

namespace Senswave.Automations.Api.Features.CreateAutomation;

public class ConditionDto
{
    public Guid OperationId { get; set; } = Guid.Empty;

    // Boolean, Number, Text or Option
    public string Type { get; set; } = string.Empty;

    public JsonObject Configuration { get; set; } = [];
}
