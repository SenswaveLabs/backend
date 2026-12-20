using System.Text.Json.Nodes;

namespace Senswave.Automations.Application.Services;

/// <summary>
/// The form in which trigger values are stored and compared: compact JSON text with default options.
/// The trigger service and the run flow must both use it, or equal values would look different.
/// </summary>
public static class TriggerValue
{
    public static string? ToComparable(JsonNode? value) => value?.ToJsonString();
}
