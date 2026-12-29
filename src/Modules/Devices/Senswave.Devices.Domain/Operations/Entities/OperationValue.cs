using System.ComponentModel.DataAnnotations.Schema;

namespace Senswave.Devices.Domain.Operations.Entities;

public class OperationValue : AuditableEntity
{
    public Guid OperationId { get; set; }

    public Operation? Operation { get; set; }

    public JsonObject InternalValue { get; set; } = [];

    [NotMapped]
    public JsonNode Value
    {
        get => InternalValue["value"] ?? JsonValue.Create("");
        set => InternalValue["value"] = value;
    }

    public DateTime ProcessedAtUtc { get; set; }
}
