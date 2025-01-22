using Senswave.Devices.Domain.Operations.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Operations.ValueObjects;

public class OperationValue
{
    public Operation Operation { get; set; }

    public JsonObject InternalValue { get; set; } = [];

    [NotMapped]
    public JsonNode Value
    {
        get => InternalValue["value"] ?? "";
        set => InternalValue["value"] = value;
    }

    public DateTime ProcessedAtUtc { get; set; } = DateTime.UtcNow;
}
