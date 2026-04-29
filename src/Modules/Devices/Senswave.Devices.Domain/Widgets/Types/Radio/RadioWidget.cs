using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json;

namespace Senswave.Devices.Domain.Widgets.Types.Radio;

public class RadioWidget(
    Widget widget,
    RadioWidgetConfiguration configuration,
    IOperation opeartion,
    ILogger<IWidget> logger) : BaseWidget(widget, opeartion)
{
    public override List<OperationType> AllowedOperationTypes => [
        OperationType.Options
    ];

    public override RadioWidgetConfiguration Configuration => configuration;

    public override Result<JsonValue> PreprocessAction(JsonValue incomingValue)
    {
        if (!_widgetEntity.Enabled)
        {
            logger.LogWarning("[Widget {WidgetId}] Widget is not enabled.", _widgetEntity.Id);
            return Result<JsonValue>.Failure(BaseWidgetErrors.WidgetIsNotEnabled);
        }

        return Result<JsonValue>.Success(incomingValue);
    }

    public override async Task<DisplayWidgetModel> ToDisplay()
    {
        var displayOptions = JsonSerializer.SerializeToNode(Configuration.Options);

        var configuration = new JsonObject
        {
            ["options"] = displayOptions
        };

        var getValueResult = await Operation.GetCurrentValue();

        if (getValueResult.IsSuccess)
        {
            configuration["runtime"] = getValueResult.Data.InternalValue;
        }

        var displayWidgetModel = new DisplayWidgetModel
        {
            Id = _widgetEntity.Id,
            Name = _widgetEntity.Name,
            Enabled = _widgetEntity.Enabled,
            Type = _widgetEntity.Type.FromWidgetType(),
            Configuration = configuration,
            CreatedAtUtc = _widgetEntity.CreatedAtUtc,
            UpdatedAtUtc = _widgetEntity.UpdatedAtUtc,
        };

        return displayWidgetModel;
    }

    public override Widget ToWidget()
    {
        var configuration = JsonSerializer.SerializeToNode(Configuration);

        _widgetEntity.Configuration = (configuration as JsonObject)!;

        return _widgetEntity;
    }

    public override async Task<Result> Validate()
    {
        var validationResult = await ValidateInternal<RadioWidget, RadioWidgetValidator>();

        if (validationResult.IsFailure)
            return validationResult;

        foreach (var option in Configuration.Options)
        {
            var optionValue = JsonValue.Create(option.OptionName);
            var isCompliant = await Operation.IsValueCompliant(optionValue);

            if (isCompliant.IsFailure)
            {
                logger.LogWarning("[Widget: {widgetId}] [Operation: {operationId}] Option value '{optionValue}' is not compliant with operation type '{operationType}'.",
                    _widgetEntity.Id,
                    Operation.Id,
                    optionValue,
                    Operation.Type);

                return Result.Failure(BaseWidgetErrors.ValueIsNotCompliantWithOperation);

            }
        }

        return Result.Success();
    }
}
