using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;

namespace Senswave.Devices.Domain.Widgets.Types.Color;

public class ColorWidget(
    Widget widget,
    ColorWidgetConfiguration configuration,
    IOperation operation,
    ILogger<IWidget> logger) : BaseWidget(widget, operation)
{
    public override List<OperationType> AllowedOperationTypes => [
        OperationType.HexColor,
    ];

    public override ColorWidgetConfiguration Configuration => configuration;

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
        var configuration = new JsonObject();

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
        _widgetEntity.Configuration = [];

        return _widgetEntity;
    }

    public override async Task<Result> Validate()
    {
        var result = await ValidateInternal<ColorWidget, ColorWidgetValidator>();

        if (result.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] [WidgetType: {widgetType}] Base validation failed.",
                _widgetEntity.Id,
                _widgetEntity.Type);
        }

        return result;
    }
}
