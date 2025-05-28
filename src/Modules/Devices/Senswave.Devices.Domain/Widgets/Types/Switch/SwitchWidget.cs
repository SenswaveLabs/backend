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
    SwitchWidgetConfiguration configuration) : BaseWidget(widget)
{
    public override List<OperationType> AllowedOperationTypes => [
        OperationType.BooleanValue,
    ];

    public override SwitchWidgetConfiguration Configuration => configuration;

    public override Result<JsonNode> PreprocessAction(JsonNode incomingValue)
    {
        return Result<JsonNode>.Success(incomingValue);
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

    public override Widget ToWidget() => _widget;

    public override Task<Result> Validate() => ValidateInternal<SwitchWidget, SwitchWidgetValidator>();
}
