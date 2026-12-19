using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Conditions;

public interface ICondition
{
    ConditionType Type { get; }

    Guid OperationId { get; }

    /// <summary>Operation types, as Devices names them, that this condition can read.</summary>
    IReadOnlyList<string> AllowedOperationTypes { get; }

    /// <summary>Values the operation must accept for the condition to be satisfiable.</summary>
    IReadOnlyList<JsonValue> ValuesToCheck { get; }

    Task<Result> Validate(CancellationToken cancellationToken);

    bool Check(JsonValue lastValue);

    AutomationCondition ToEntity();
}
