using FluentValidation;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Services;
using Senswave.Devices.Domain.Operations.Types.Boolean;
using Senswave.Devices.Domain.Operations.Types.Integer;
using Senswave.Devices.Domain.Operations.Types.Number;
using Senswave.Devices.Domain.Operations.Types.Text;
using System.Text.Json;

namespace Senswave.Devices.Application.Operations.Services;

public class OperationConfigurationValidator(ILogger<OperationConfigurationValidator> logger) : IOperationConfigurationValidator
{
    private static readonly Error InvalidType = Error.Failure("InvalidOperationType");
    private static readonly Error ParsingFail = Error.Failure("ParsingFail");
    private static readonly Error ValidationError = Error.Failure("OperationValidationError");

    public Task<Result<string>> Validate(OperationType operationType, string configuration)
        => operationType switch
        {
            OperationType.TextValue => Validate(configuration, new TextValidator()),
            OperationType.BooleanValue => Validate(configuration, new BooleanValidator()),
            OperationType.NumberValue => Validate(configuration, new NumberValidator()),
            OperationType.IntegerValue => Validate(configuration, new IntegerValidator()),
            _ => Task.FromResult(Result<string>.Failure([InvalidType]) as Result<string>),
        };

    private async Task<Result<string>> Validate<T>(string configuration, IValidator<T> validator)
    {
        try
        {
            var operation = JsonSerializer.Deserialize<T>(configuration);

            if (operation == null)
                return Result<string>.Failure([ParsingFail]);

            var result = await validator.ValidateAsync(operation);

            if (!result.IsValid)
                return Result<string>.Failure([ValidationError]);

            var validConfiguration = JsonSerializer.Serialize(operation);

            return Result<string>.Success(validConfiguration);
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
