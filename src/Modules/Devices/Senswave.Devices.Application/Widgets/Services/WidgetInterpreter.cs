using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Devices.Entities;
using Senswave.Devices.Domain.Devices.Models;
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

    private static readonly Error InvalidType = Error.Failure("InvalidWidgetType");
    private static readonly Error ParsingFail = Error.Failure("ParsingFail");
    private static readonly Error FailedToFindWidget = Error.Failure("FailedToFindWidget");

    #endregion

    public async Task<Result<DisplayWidgetModel>> Interpret(Guid widgetId, CancellationToken cancellationToken)
    {
        var device = await repository.GetWidget(widgetId, cancellationToken);

        if (device is null)
            return Result<DisplayWidgetModel>.Failure(FailedToFindWidget);

        return await Interpret(device);
    }

    /// <summary>
    /// Requires Widget entity with Operation.
    /// </summary>
    /// <param name="widget"></param>
    /// <returns></returns>
    public Task<Result<DisplayWidgetModel>> Interpret(Widget widget) => widget.Type switch
    {
        WidgetType.Button => Task.FromResult(Interpret<ButtonWidget>(widget)),
        WidgetType.RadioButton => Task.FromResult(Interpret<RadioButtonWidget>(widget)),
        WidgetType.Switch => Task.FromResult(Interpret<SwitchWidget>(widget)),
        WidgetType.Slider => Task.FromResult(Interpret<SliderWidget>(widget)),
        _ => Task.FromResult(Result<DisplayWidgetModel>.Failure([InvalidType])),
    };

    private Result<DisplayWidgetModel> Interpret<T>(Widget widget) where T : BaseWidget
    {
        try
        {
            var widgetConfiguration = JsonSerializer.Deserialize<T>(widget.WidgetConfiguration);

            if (widgetConfiguration == null)
                return Result<DisplayWidgetModel>.Failure([ParsingFail]);

            var data = widgetConfiguration.ToDisplay(widget.Operation);

            var positionModel = new JsonObject()
            {
                ["X"] = JsonValue.Create<int>(widget.Position.X),
                ["Y"] = JsonValue.Create<int>(widget.Position.Y),
                ["Width"] = JsonValue.Create<int>(widget.Position.Width),
                ["Height"] = JsonValue.Create<int>(widget.Position.Height)
            };

            var model = new DisplayWidgetModel
            {
                Id = widget.Id,
                Name = widget.Layout.Name,
                Icon = widget.Layout.Icon,  
                Type = widget.Type,
                Enabled = widget.WidgetEnabled,
                Display = data,
                Position = positionModel,
                CreatedAtUtc = widget.CreatedAtUtc,
                UpdatedAtUtc = widget.UpdatedAtUtc
            };

            return Result<DisplayWidgetModel>.Success(model);
        }
        catch (JsonException ex)
        {
            logger.LogCritical("Failed to parse widget configuration: {ex}", ex);
            return Result<DisplayWidgetModel>.Failure([ParsingFail]);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to parse widget configuration: {ex}", ex);
            return Result<DisplayWidgetModel>.Failure([ParsingFail]);
        }
    }
}
