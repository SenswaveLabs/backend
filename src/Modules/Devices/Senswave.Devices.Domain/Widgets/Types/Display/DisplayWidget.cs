using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;

namespace Senswave.Devices.Domain.Widgets.Types.Display;

public sealed class DisplayWidget(
    Widget widget,
    OperationFactory operationFactory,
    DisplayWidgetConfiguration configuration,
    ILogger<IWidget> logger) : BaseWidget(operationFactory, widget)
{
    public override DisplayWidgetConfiguration Configuration => configuration;

    public override List<OperationType> AllowedOperationTypes => [
        OperationType.Integer,
        OperationType.Number,
        OperationType.Text
    ];

    public override Result<JsonValue> PreprocessAction(JsonValue incomingValue) => Result<JsonValue>.Failure(BaseWidgetErrors.ActionIsNotSupported);

    public override Task<DisplayWidgetModel> ToDisplay()
    {
        var getValueResult = _operation.GetLatestValue();

        var configuration = new JsonObject()
        {
            ["unit"] = Configuration.Unit
        };

        if (getValueResult.IsSuccess)
        {
            configuration["runtime"] = getValueResult.Data.InternalValue;
        }

        var displayWidgetModel = new DisplayWidgetModel()
        {
            Id = _widgetEntity.Id,

            Name = _widgetEntity.Name,
            Enabled = _widgetEntity.Enabled,
            Type = _widgetEntity.Type.FromWidgetType(),

            Configuration = configuration,

            CreatedAtUtc = _widgetEntity.CreatedAtUtc,
            UpdatedAtUtc = _widgetEntity.UpdatedAtUtc,
        };

        return Task.FromResult(displayWidgetModel);
    }

    public override Widget ToWidget()
    {
        _widgetEntity.Configuration = new JsonObject
        {
            ["unit"] = Configuration.Unit
        };

        return _widgetEntity;
    }

    public override async Task<Result> Validate()
    {
        var result = await ValidateInternal<DisplayWidget, DisplayWidgetValidator>();

        if (result.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] [WidgetType: {widgetType}] Base validation failed.",
                _widgetEntity.Id,
                _widgetEntity.Type);
        }

        return result;
    }
}
