using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Operations.Types.Characteristics.Range;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Slider;

public class SliderWidget(Widget widget,
    SliderWidgetConfiguration configuration,
    OperationFactory operationFactory,
    ILogger<IWidget> logger) : BaseWidget(widget)
{
    public override List<OperationType> AllowedOperationTypes => [
        OperationType.Integer,
        OperationType.Number
    ];

    public override SliderWidgetConfiguration Configuration => configuration;

    public override Result<JsonValue> PreprocessAction(JsonValue incomingValue)
    {
        if (!_widget.Enabled)
        {
            logger.LogWarning("[Widget {WidgetId}] Widget is not enabled.", _widget.Id);
            return Result<JsonValue>.Failure(BaseWidgetErrors.WidgetIsNotEnabled);
        }

        return Result<JsonValue>.Success(incomingValue);
    }

    public override async Task<DisplayWidgetModel> ToDisplay()
    {
        var configuration = new JsonObject()
        {
            ["step"] = JsonValue.Create(Configuration.Step)
        };

        var operationResult = operationFactory.Create(_operation);

        if (operationResult.IsSuccess)
        {
            var rangeCharacteristic = operationResult.Data as IRangeCharacteristic;

            var rangeResult = await rangeCharacteristic!.GetDisplayRange();

            if (rangeResult.IsFailure)
            {
                // todo log failure
            }

            configuration["range"] = rangeResult.Data;
        }

        var getValueResult = _operation.GetLatestValue();

        if (getValueResult.IsSuccess)
        {
            configuration["runtime"] = getValueResult.Data.InternalValue;
        }

        var displayWidgetModel = new DisplayWidgetModel()
        {
            Id = _widget.Id,

            Name = _widget.Name,
            Enabled = _widget.Enabled,
            Type = _widget.Type.FromWidgetType(),

            Configuration = configuration,

            CreatedAtUtc = _widget.CreatedAtUtc,
            UpdatedAtUtc = _widget.UpdatedAtUtc,
        };


        return displayWidgetModel;
    }

    public override Widget ToWidget()
    {
        _widget.Configuration = new JsonObject
        {
            ["step"] = JsonValue.Create(Configuration.Step)
        };

        return _widget;
    }

    public override async Task<Result> Validate()
    {
        var validationResult = await ValidateInternal<SliderWidget, SliderWidgetValidator>();

        if (validationResult.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] [WidgetType: {widgetType}] Base validation failed.",
                _widget.Id,
                _widget.Type);

            return validationResult;
        }

        var factoryResult = operationFactory.Create(_operation);

        if (factoryResult.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] [WidgetType: {widgetType}] Failed to create operation.",
                _widget.Id,
                _widget.Type);

            return Result.Failure(factoryResult.Errors);
        }

        var operation = factoryResult.Data;

        if (operation is IRangeCharacteristic rangeCharacteristic)
        {
            var characteristicResult = await rangeCharacteristic.ValidateStep(Configuration.Step!);

            if (characteristicResult.IsFailure) 
            {
                logger.LogError("[Widget: {widgetId}] [WidgetType: {widgetType}] Failed to validate characteristic.",
                _widget.Id,
                _widget.Type);
            }

            return  characteristicResult;
        }

        return Result.Failure(Error.Validation("RangeCharacteristicTypeNotSupported", "Range Characteristic type is not supported"));
    }
}
