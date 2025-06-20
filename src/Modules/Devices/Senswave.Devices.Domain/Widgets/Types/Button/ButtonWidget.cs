using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public sealed class ButtonWidget(
    Widget widget,
    ButtonWidgetConfiguration configuration,
    OperationFactory operationFactory,
    ILogger<IWidget> logger) : BaseWidget(widget)
{
    public override ButtonWidgetConfiguration Configuration => configuration;

    public override List<OperationType> AllowedOperationTypes => [
        OperationType.Boolean,
        OperationType.Integer,
        OperationType.Number,
        OperationType.Text,
        OperationType.Options,
        OperationType.HexColor,
    ];

    public override async Task<Result> Validate()
    {
        var validationResult = await ValidateInternal<ButtonWidget, ButtonWidgetValidator>();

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

        var isValueCompliant = await factoryResult.Data.IsValueCompliant(Configuration.Value);

        if (!isValueCompliant)
        {
            logger.LogError(" [Widget: {widgetId}] [WidgetType: {widgetType}] Value '{value}' is not compliant with operation type '{operationType}'.",
                _widget.Id,
                _widget.Type,
                Configuration.Value);

            return Result.Failure(BaseWidgetErrors.ValueIsNotCompliantWithOperation);
        }

        return Result.Success();
    }

    public override Result<JsonValue> PreprocessAction(JsonValue value)
    {
        if (!_widget.Enabled)
        {
            logger.LogWarning("[Widget {WidgetId}] Widget is not enabled.", _widget.Id);
            return Result<JsonValue>.Failure(BaseWidgetErrors.WidgetIsNotEnabled);
        }

        return Result<JsonValue>.Success(configuration.Value);
    }
    
    public override Task<DisplayWidgetModel> ToDisplay() => Task.FromResult(new DisplayWidgetModel
    {
        Id = _widget.Id,
        Name = _widget.Name,
        Enabled = _widget.Enabled,
        Type = _widget.Type.FromWidgetType(),

        Configuration = new JsonObject(),

        CreatedAtUtc = _widget.CreatedAtUtc,
        UpdatedAtUtc = _widget.UpdatedAtUtc,
    });


    public override Widget ToWidget()
    {
        _widget.Configuration = new JsonObject
        {
            ["value"] = Configuration.Value
        };

        return _widget;
    }
}
