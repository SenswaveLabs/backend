using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Switch;

public class SwitchWidget(
    Widget widget,
    SwitchWidgetConfiguration configuration,
    ILogger<IWidget> logger) : BaseWidget(widget)
{
    public override List<OperationType> AllowedOperationTypes => [
        OperationType.Boolean,
    ];

    public override SwitchWidgetConfiguration Configuration => configuration;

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
        var configuration = new JsonObject();

        var getValueResult = _operation.GetLatestValue();

        if (getValueResult.IsSuccess)
        {
            configuration["runtime"] = getValueResult.Data.InternalValue;
        }

        var displayWidgetModel = new DisplayWidgetModel()
        {
            Id = _widget.Id,
            Name = _widget.Name,
            Type = _widget.Type.ToString(),
            Enabled = _widget.Enabled,

            Configuration = configuration,

            UpdatedAtUtc = _widget.UpdatedAtUtc,
            CreatedAtUtc = _widget.CreatedAtUtc
        };

        return Task.FromResult(displayWidgetModel);
    }

    public override Widget ToWidget()
    {
        _widget.Configuration = [];
        return _widget;
    }

    public override async Task<Result> Validate()
    {
        var result = await ValidateInternal<SwitchWidget, SwitchWidgetValidator>();

        if (result.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] [WidgetType: {widgetType}] Base validation failed.",
                _widget.Id,
                _widget.Type);
        }

        return result;
    }
}
