using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Triggers.Types.Operation;
using System.Text.Json;

namespace Senswave.Automations.Domain.Triggers;

public sealed class TriggerFactory
{
    private static Error FailedToCreateTrigger =>
        Error.Validation("InvalidTriggerConfiguration", "Trigger configuration is not valid.");

    public Result<ITrigger> Create(AutomationTrigger entity)
    {
        try
        {
            ITrigger? trigger = entity.Type switch
            {
                TriggerType.Operation => entity.Configuration.Deserialize<OperationTriggerConfiguration>() is { } c
                    ? new OperationTrigger(entity, WithOperation(c, entity))
                    : null,
                _ => null
            };

            return trigger is null
                ? Result<ITrigger>.Failure(FailedToCreateTrigger)
                : Result<ITrigger>.Success(trigger);
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or FormatException)
        {
            return Result<ITrigger>.Failure(FailedToCreateTrigger);
        }
    }

    private static OperationTriggerConfiguration WithOperation(OperationTriggerConfiguration configuration, AutomationTrigger entity)
    {
        configuration.OperationId = entity.OperationId ?? Guid.Empty;
        return configuration;
    }

    public async Task<Result<ITrigger>> TryInitialize(
        TriggerType type,
        Guid? operationId,
        JsonObject configuration,
        CancellationToken cancellationToken)
    {
        var entity = new AutomationTrigger
        {
            Type = type,
            OperationId = operationId,
            Configuration = configuration,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        var result = Create(entity);
        if (result.IsFailure)
            return result;

        var validation = await result.Data.Validate(cancellationToken);

        return validation.IsFailure ? Result<ITrigger>.Failure(FailedToCreateTrigger) : result;
    }
}
