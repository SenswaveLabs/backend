using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Radio;

public class RadioWidget(
    Widget widget,
    RadioWidgetConfiguration configuration,
    OperationFactory operationFactory,
    ILogger<IWidget> logger) : BaseWidget(widget)
{
    public override List<OperationType> AllowedOperationTypes => [
        OperationType.Options
    ];

    public override RadioWidgetConfiguration Configuration => configuration;

    public override Result<JsonValue> PreprocessAction(JsonValue incomingValue)
    {
        if (!_widget.Enabled)
        {
            logger.LogWarning("[Widget {WidgetId}] Widget is not enabled.", _widget.Id);
            return Result<JsonValue>.Failure(BaseWidgetErrors.WidgetIsNotEnabled);
        }

        return Result<JsonValue>.Success(incomingValue);
    }

    public override Task<DisplayWidgetModel> ToDisplay()
    {
        var displayOptions = JsonSerializer.SerializeToNode(Configuration.Options);

        var configuration = new JsonObject
        {
            ["options"] = displayOptions
        };

        var getValueResult = _operation.GetLatestValue();

        if (getValueResult.IsSuccess)
        {
            configuration["runtime"] = getValueResult.Data.InternalValue;
        }

        var displayWidgetModel = new DisplayWidgetModel
        {
            Id = _widget.Id,
            Name = _widget.Name,
            Enabled = _widget.Enabled,
            Type = _widget.Type.FromWidgetType(),
            Configuration = configuration,
            CreatedAtUtc = _widget.CreatedAtUtc,
            UpdatedAtUtc = _widget.UpdatedAtUtc,
        };

        return Task.FromResult(displayWidgetModel);
    }

    public override Widget ToWidget()
    {
        var configuration = JsonSerializer.SerializeToNode(Configuration);

        _widget.Configuration = (configuration as JsonObject)!;

        return _widget;
    }

    public override async Task<Result> Validate()
    {
        var validationResult = await ValidateInternal<RadioWidget, RadioWidgetValidator>();

        if (validationResult.IsFailure)
            return validationResult;

        var factoryResult = operationFactory.Create(_operation);

        if (factoryResult.IsFailure)
            return Result.Failure(factoryResult.Errors);

        var operation = factoryResult.Data;

        foreach(var option in Configuration.Options)
        {
            var optionValue = JsonValue.Create(option.OptionName);
            var isCompliant = await operation.IsValueCompliant(optionValue);

            if (isCompliant.IsFailure)
            {
                logger.LogWarning("[Widget: {widgetId}] [Operation: {operationId}] Option value '{optionValue}' is not compliant with operation type '{operationType}'.",
                    _widget.Id,
                    _operation.Id,
                    optionValue,
                    _operation.Type);

                return Result.Failure(BaseWidgetErrors.ValueIsNotCompliantWithOperation);

            }
        }

        return Result.Success();
    }
}
