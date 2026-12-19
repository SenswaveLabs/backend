using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Entities;

public class AutomationResult : AuditableEntity
{
    public Automation Automation { get; set; } = null!;

    public ResultType Type { get; set; }

    /// <summary>Required for <see cref="ResultType.Operation"/>; empty for result types without an operation.</summary>
    public Guid? OperationId { get; set; }

    /*
     * Operation -> {"value": true} | {"value": 50} | {"value": "Eco"}
     */
    public JsonObject Configuration { get; set; } = [];
}
