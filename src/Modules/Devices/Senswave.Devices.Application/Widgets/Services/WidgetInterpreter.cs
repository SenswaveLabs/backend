using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Services;
using Senswave.Devices.Domain.Widgets.Types;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Types.RadioButton;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Application.Widgets.Services;

public class WidgetInterpreter(ILogger<WidgetInterpreter> logger) : IWidgetInterpreter
{
    private static readonly Error InvalidType = Error.Failure("InvalidWidgetType");
    private static readonly Error ParsingFail = Error.Failure("ParsingFail");

    /// <summary>
    /// Requires Widget entity with Operation.
    /// </summary>
    /// <param name="widget"></param>
    /// <returns></returns>
    public Task<Result<WidgetDisplayModel>> Interpret(Widget widget) => widget.Type switch
    {
        WidgetType.Button => Task.FromResult(Interpret<ButtonWidget>(widget)),
        WidgetType.RadioButton => Task.FromResult(Interpret<RadioButtonWidget>(widget)),
        WidgetType.Switch => Task.FromResult(Interpret<SwitchWidget>(widget)),
        _ => Task.FromResult(Result<WidgetDisplayModel>.Failure([InvalidType])),
    };

    private Result<WidgetDisplayModel> Interpret<T>(Widget widget) where T : BaseWidget
    {
        try
        {
            var widgetConfiguration = JsonSerializer.Deserialize<T>(widget.WidgetConfiguration);

            if (widgetConfiguration == null)
                return Result<WidgetDisplayModel>.Failure([ParsingFail]);

            var data = widgetConfiguration.ToDisplay(widget.Operation);

            // TODO: GetWidgetsEndpoint basing on DashboardId
            // TODO: Endpint tests
            // TODO: Basic Live Update Implementation for device

            var positionModel = new JsonObject()
            {
                ["X"] = JsonValue.Create<int>(widget.Position.X),
                ["Y"] = JsonValue.Create<int>(widget.Position.Y),
                ["Width"] = JsonValue.Create<int>(widget.Position.Width),
                ["Height"] = JsonValue.Create<int>(widget.Position.Height)
            };

            var model = new WidgetDisplayModel
            {
                Name = widget.Layout.Name,
                Type = widget.Type,
                Enabled = widget.WidgetEnabled,
                Display = data,
                Position = positionModel,
                CreatedAtUtc = widget.CreatedAtUtc,
                UpdatedAtUtc = widget.UpdatedAtUtc
            };

            return Result<WidgetDisplayModel>.Success(model);
        }
        catch (JsonException ex)
        {
            logger.LogCritical("Failed to parse widget configuration: {ex}", ex);
            return Result<WidgetDisplayModel>.Failure([ParsingFail]);
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to parse widget configuration: {ex}", ex);
            return Result<WidgetDisplayModel>.Failure([ParsingFail]);
        }
    }
}
