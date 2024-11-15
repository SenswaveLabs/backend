using FluentValidation;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using System.Text.Json;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetConfigurationValidator(ILogger<WidgetConfigurationValidator> logger) : IWidgetConfigurationValidator
{
    private static readonly Error InvalidType = Error.Failure("InvalidWidgetType");
    private static readonly Error ParsingFail = Error.Failure("ParsingFail");
    private static readonly Error ValidationError = Error.Failure("WidgetValidationError");
    private static readonly Error FailedToFindValidator = Error.ServerError("FailedToFindValidator");

    public Task<IResult<string>> Validate(WidgetType widgetType, string configuration, OperationType operationType) => widgetType switch
    {
        WidgetType.Button => Validate<ButtonWidget>(configuration, operationType),
        //WidgetType.ValueDisplay => Validate<ValueDisplayWidget>(configuration, operationType),
        //WidgetType.TextSender => Validate<TextSenderWidget>(configuration, operationType),
        WidgetType.RadioButton => Validate<RadioButtonWidget>(configuration, operationType),
        WidgetType.Switch => Validate<SwitchWidget>(configuration, operationType),
        _ => Task.FromResult(Result<string>.Failure([InvalidType]) as IResult<string>),
    };

    private async Task<IResult<string>> Validate<T>(string configuration, OperationType operationType)
    {
        try
        {
            var validatorType = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .FirstOrDefault(t => typeof(IValidator<T>).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            if (validatorType == null)
            {
                logger.LogError("No validator found for type {Type}", typeof(T));
                return Result<string>.Failure([FailedToFindValidator]);
            }

            if (Activator.CreateInstance(validatorType, [operationType]) is not IValidator<T> validator)
            {
                logger.LogError("Failed to create an instance of validator for type {Type}", typeof(T));
                return Result<string>.Failure([FailedToFindValidator]);
            }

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
            logger.LogError("Failed to parse widget configuration: {ex}", ex);
            return Result<string>.Failure([ParsingFail]);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to parse widget configuration: {ex}", ex);
            return Result<string>.Failure([ParsingFail]);
        }
    }
}
