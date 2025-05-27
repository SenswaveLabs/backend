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
    OperationFactory operationFactory) : BaseWidget(widget)
{
    public override List<OperationType> AllowedOperationTypes => [
        OperationType.IntegerValue,
        OperationType.NumberValue
    ];

    public override SliderWidgetConfiguration Configuration => configuration;

    public override Result<JsonNode> PreprocessAction(JsonNode incomingValue)
    {
        return Result<JsonNode>.Success(incomingValue);
    }

    public override async Task<DisplayWidgetModel> ToDisplay()
    {
        var getValueResult = _operation.GetLatestValue();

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
        if (!AllowedOperationTypes.Contains(_operation.Type))
            return Result.Failure(OperationTypeNotSupported);

        var validator = new SliderWidgetValidator();

        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult();

        var factoryResult = operationFactory.Create(_operation);

        if (factoryResult.IsFailure)
            return Result.Failure(factoryResult.Errors);

        var operation = factoryResult.Data;

        if (operation is IRangeCharacteristic rangeCharacteristic)
            return await rangeCharacteristic.ValidateStep(Configuration.Step!);

        return Result.Failure(Error.Validation("RangeCharacteristicTypeNotSupported", "Range Characteristic type is not supported"));
    }
}
