using System.Text.Json;
using System.Text.Json.Nodes;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Services;
using Senswave.Automations.Domain.Types.Condition;
using Senswave.Automations.Domain.Types.Condition.BooleanCondition;
using Senswave.Automations.Domain.Types.Condition.NumericCondition;
using Senswave.Automations.Domain.Types.Condition.TextCondition;

namespace Senswave.Automations.Application.Services;

public class AutomationConditionValidator(ILogger<AutomationConditionValidator> logger)
    : IAutomationConditionValidator
{

    private static readonly Error InvalidType = Error.Failure("InvalidConditionType");
    private static readonly Error ParsingFail = Error.Failure("ParsingFail");
    private static readonly Error ValidationError = Error.Failure("ConditionValidationError");


    public async Task<Result<string>> Validate(IList<AutomationCondition> conditions,
        CancellationToken cancellationToken)
    {
        foreach (var condition in conditions)
        {
            if (!await Validate(condition, cancellationToken))
                return Result<string>.Failure([ValidationError]);
        }

        return Result<string>.Success("");
    }


    private async Task<Result<string>> Validate(AutomationCondition condition, CancellationToken cancellationToken)
        => condition.ConditionType switch
        {
            AutomationConditionType.BooleanCondition => await Validate<BooleanCondition>(condition.ConditionConfiguration,
                condition.OperationId, new BooleanConditionValidator()),
            AutomationConditionType.NumberCondition => await Validate<NumericCondition>(condition.ConditionConfiguration,
                condition.OperationId, new NumericConditionValidator()),
            AutomationConditionType.TextCondition => await Validate<TextCondition>(condition.ConditionConfiguration,
                condition.OperationId, new TextConditionValidator()),
            _ => Result<string>.Failure([InvalidType])
        };

    private async Task<Result<string>> Validate<T>(JsonObject config, Guid operationId, IValidator<T> validator)
    where T: BaseCondition
    {
        try
        {
            var condition = JsonSerializer.Deserialize<T>(config);
            
            if (condition == null)
                return Result<string>.Failure([ParsingFail]);
            
            condition.OperationId = operationId;
            var result = await validator.ValidateAsync(condition);

            if (!result.IsValid)
                return Result<string>.Failure([ValidationError]);

            return Result<string>.Success("");
        }
        catch (JsonException ex)
        {
            logger.LogError("Failed to parse configuration: {ex}", ex);
            return Result<string>.Failure([ParsingFail]);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to parse configuration: {ex}", ex);
            return Result<string>.Failure([ParsingFail]);
        }
    }
}