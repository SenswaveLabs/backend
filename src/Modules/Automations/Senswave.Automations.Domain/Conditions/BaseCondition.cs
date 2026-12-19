using FluentValidation;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Domain.Conditions;

public abstract class BaseCondition<TConfiguration>(AutomationCondition entity, TConfiguration configuration)
    : ICondition where TConfiguration : class
{
    protected static Error InvalidConfiguration =>
        Error.Validation("InvalidConditionConfiguration", "Condition configuration is not valid.");

    protected TConfiguration Configuration => configuration;

    public ConditionType Type => entity.Type;

    public Guid OperationId => entity.OperationId;

    public abstract IReadOnlyList<string> AllowedOperationTypes { get; }

    public abstract IReadOnlyList<JsonValue> ValuesToCheck { get; }

    protected abstract IValidator<TConfiguration> Validator { get; }

    public async Task<Result> Validate(CancellationToken cancellationToken)
    {
        if (entity.OperationId == Guid.Empty)
            return Result.Failure(InvalidConfiguration);

        var validation = await Validator.ValidateAsync(configuration, cancellationToken);

        return validation.IsValid ? Result.Success() : Result.Failure(InvalidConfiguration);
    }

    public abstract bool Check(JsonValue lastValue);

    public AutomationCondition ToEntity() => entity;
}
