using Senswave.Automations.Domain.Enums;
using System.Text.Json;

namespace Senswave.Automations.Domain.ValueObjects;

public class AutomationResult
{
    public ResultType ResultType { get; set; }

    public JsonDocument ResultConfiguration { get; set; }
}
