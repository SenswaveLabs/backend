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

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetActionService(
    IWidgetQueryRepository repository,
    ILogger<WidgetActionService> logger) : IWidgetActionService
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

            if (widget.Operation.OperationValues.Any())
            {
                currentValue = widget.Operation.OperationValues
                    .OrderByDescending(x => x.ProcessedAtUtc)
                    .First().Value!;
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
}
