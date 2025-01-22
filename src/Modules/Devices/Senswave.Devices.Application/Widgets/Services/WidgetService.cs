using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Types;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.Domain.Widgets.Types.Slider;
using FluentValidation;
using Senswave.Devices.Domain.Operations.Enums;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetService(
    IWidgetQueryRepository repository,
    ILogger<WidgetService> logger) : IWidgetService
{
    private static readonly Error WidgetWasRemovedInProcessingTime = Error.NotFound("WidgetWasRemovedInProcessingTime");
    private static readonly Error InvalidWidgetType = Error.Failure("InvalidWidgetType");
    private static readonly Error FailedToCalculateValue = Error.Failure("FailedToCalculateValue");

    public async Task<Result<string>> AssembleValue(Guid widgetId, string value, CancellationToken cancellationToken)
    {
        try
        {
            var widget = await repository.GetWidget(widgetId, cancellationToken);

            if (widget is null)
                return Result<string>.Failure(WidgetWasRemovedInProcessingTime);

            var currentValue = "";

            if (widget.Operation.Values.Any())
            {
                ////TODO: FIX THIS
                //currentValue = widget.Operation.Values
                //    .OrderByDescending(x => x.ProcessedAtUtc)
                //    .First().Value!;
            }

            return widget.Type switch
            {
                WidgetType.Button => AssembleValue<ButtonWidget>(widget, value, currentValue),
                WidgetType.RadioButton => AssembleValue<RadioButtonWidget>(widget, value, currentValue),
                WidgetType.Switch => AssembleValue<SwitchWidget>(widget, value, currentValue),
                WidgetType.Slider => AssembleValue<SliderWidget>(widget, value, currentValue),
                _ => Result<string>.Failure([InvalidWidgetType]),
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Widget: {widgetId}] Failed to calculate wdiget value.", widgetId);
            return Result<string>.Failure(FailedToCalculateValue);
        }
    }

    private Result<string> AssembleValue<T>(Widget entity, string value, string currentValue) where T : BaseWidget
    {
        try
        {
            var widget = JsonSerializer.Deserialize<T>(entity.WidgetConfiguration)!;
            var outValue = widget.AssembleValue(value, currentValue);
            return Result<string>.Success(outValue);
        }
        catch (JsonException ex)
        {
            logger.LogCritical(ex, "[Widget: {widgetId}] Failed to load stored configuration for widget.", entity.Id);
            return Result<string>.Failure(FailedToCalculateValue);
        }
    }


    private static readonly Error InvalidType = Error.Failure("InvalidWidgetType");
    private static readonly Error ParsingFail = Error.Failure("ParsingFail");
    private static readonly Error ValidationError = Error.Failure("WidgetValidationError");
    private static readonly Error FailedToFindValidator = Error.ServerError("FailedToFindValidator");

    public Task<Result<string>> Validate(WidgetType widgetType, string configuration, OperationType operationType) => widgetType switch
    {
        WidgetType.Button => Validate<ButtonWidget>(configuration, operationType),
        WidgetType.RadioButton => Validate<RadioButtonWidget>(configuration, operationType),
        WidgetType.Switch => Validate<SwitchWidget>(configuration, operationType),
        WidgetType.Slider => Validate<SliderWidget>(configuration, operationType),
        _ => Task.FromResult(Result<string>.Failure([InvalidType]) as Result<string>),
    };

    private async Task<Result<string>> Validate<T>(string configuration, OperationType operationType)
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
