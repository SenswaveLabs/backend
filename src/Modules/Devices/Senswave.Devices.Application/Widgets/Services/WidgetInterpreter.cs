using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.Types;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.Domain.Widgets.Types.Slider;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetInterpreter(
    IWidgetQueryRepository repository,
    ILogger<WidgetInterpreter> logger) : IWidgetInterpreter
{
    #region Error

    private static readonly Error FailedToFindWidget = Error.Failure("FailedToFindWidget");

    #endregion

    public async Task<Result<DisplayWidgetModel>> Interpret(Guid widgetId, CancellationToken cancellationToken)
    {
        var device = await repository.GetWidget(widgetId, cancellationToken);

        if (device is null)
            return Result<DisplayWidgetModel>.Failure(FailedToFindWidget);

        var interpreted = await Interpret(device);

        return Result<DisplayWidgetModel>.Success(interpreted);
    }

    /// <summary>
    /// Requires Widget entity with Operation.
    /// </summary>
    /// <param name="widget"></param>
    /// <returns></returns>
    public Task<DisplayWidgetModel> Interpret(Widget widget) => widget.Type switch
    {
        WidgetType.Button => Task.FromResult(Interpret<ButtonWidget>(widget)),
        WidgetType.RadioButton => Task.FromResult(Interpret<RadioButtonWidget>(widget)),
        WidgetType.Switch => Task.FromResult(Interpret<SwitchWidget>(widget)),
        WidgetType.Slider => Task.FromResult(Interpret<SliderWidget>(widget)),
        _ => Task.FromResult(InvalidWidget(widget)),
    };

    private static DisplayWidgetModel InvalidWidget(Widget widget)
    {
        var model = new DisplayWidgetModel
        {
            Id = widget.Id,
            Name = widget.Layout.Name,
            Icon = widget.Layout.Icon,
            Type = WidgetType.Invalid,
            Enabled = widget.WidgetEnabled,
            CreatedAtUtc = widget.CreatedAtUtc,
            UpdatedAtUtc = widget.UpdatedAtUtc
        };

        return model;
    }

    private DisplayWidgetModel Interpret<T>(Widget widget) where T : BaseWidget
    {
        var model = new DisplayWidgetModel
        {
            Id = widget.Id,
            Name = widget.Layout.Name,
            Icon = widget.Layout.Icon,
            Enabled = widget.WidgetEnabled,
            CreatedAtUtc = widget.CreatedAtUtc,
            UpdatedAtUtc = widget.UpdatedAtUtc
        };

        try
        {
            var positionModel = new JsonObject()
            {
                ["X"] = JsonValue.Create<int>(widget.Position.X),
                ["Y"] = JsonValue.Create<int>(widget.Position.Y),
                ["Width"] = JsonValue.Create<int>(widget.Position.Width),
                ["Height"] = JsonValue.Create<int>(widget.Position.Height)
            };

            model.Position = positionModel;

            var widgetConfiguration = JsonSerializer.Deserialize<T>(widget.WidgetConfiguration);

            if (widgetConfiguration == null)
            {
                model.Type = WidgetType.Invalid;
                return model;
            }

            var data = widgetConfiguration.ToDisplay(widget.Operation);

            model.Display = data;
            model.Type = widget.Type;

            return model;
        }
        catch (JsonException ex)
        {
            logger.LogCritical("Failed to parse widget configuration: {ex}", ex);
            model.Type = WidgetType.Invalid;
            return model;
        }
        catch (Exception ex)
        {
            logger.LogCritical("Failed to parse widget configuration: {ex}", ex);
            model.Type = WidgetType.Invalid;
            return model;
        }
    }
}
