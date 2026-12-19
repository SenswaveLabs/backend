using Senswave.Automations.Domain.Conditions.Types.Boolean;
using Senswave.Automations.Domain.Conditions.Types.Number;
using Senswave.Automations.Domain.Conditions.Types.Option;
using Senswave.Automations.Domain.Conditions.Types.Text;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using System.Text.Json;

namespace Senswave.Automations.Domain.Conditions;

public sealed class ConditionFactory
{
    private static Error FailedToCreateCondition =>
        Error.Validation("InvalidConditionConfiguration", "Condition configuration is not valid.");

    public Result<ICondition> Create(AutomationCondition entity)
    {
        try
        {
            ICondition? condition = entity.Type switch
            {
                ConditionType.Boolean => Read<BooleanConditionConfiguration>(entity) is { } c ? new BooleanCondition(entity, c) : null,
                ConditionType.Number => Read<NumberConditionConfiguration>(entity) is { } c ? new NumberCondition(entity, c) : null,
                ConditionType.Text => Read<TextConditionConfiguration>(entity) is { } c ? new TextCondition(entity, c) : null,
                ConditionType.Option => Read<OptionConditionConfiguration>(entity) is { } c ? new OptionCondition(entity, c) : null,
                _ => null
            };

            return condition is null
                ? Result<ICondition>.Failure(FailedToCreateCondition)
                : Result<ICondition>.Success(condition);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            return Result<ICondition>.Failure(FailedToCreateCondition);
        }
    }

    public async Task<Result<ICondition>> TryInitialize(
        Guid operationId,
        ConditionType type,
        JsonObject configuration,
        CancellationToken cancellationToken)
    {
        var entity = new AutomationCondition
        {
            OperationId = operationId,
            Type = type,
            Configuration = configuration,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var condition = Create(entity);
        if (condition.IsFailure)
            return condition;

        var validation = await condition.Data.Validate(cancellationToken);

        return validation.IsFailure
            ? Result<ICondition>.Failure(FailedToCreateCondition)
            : condition;
    }

    private static T? Read<T>(AutomationCondition entity) where T : class =>
        entity.Configuration.Deserialize<T>();
}
