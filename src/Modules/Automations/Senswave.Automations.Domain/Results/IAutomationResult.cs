using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Results;

public interface IAutomationResult
{
    ResultType Type { get; }

    Guid? OperationId { get; }

    /// <summary>Values the operation must accept; empty for result types without an operation.</summary>
    IReadOnlyList<JsonValue> ValuesToCheck { get; }

    Task<Result> Validate(CancellationToken cancellationToken);

    AutomationResult ToEntity();
}
