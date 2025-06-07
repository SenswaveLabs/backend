using Microsoft.Extensions.Logging;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Widgets.Types;
using System.Text.Json.Nodes;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Types.Empty;
using Senswave.Devices.Domain.Widgets.Types.Invalid;
using Senswave.Devices.Domain.Widgets.Types.Display;
using Senswave.Devices.Domain.Widgets.Types.Slider;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using Senswave.Devices.Domain.Widgets.Types.Radio;
using Senswave.Devices.Domain.Widgets.Types.Color;

namespace Senswave.Devices.Domain.Widgets.Factory;

public class WidgetFactory( 
    OperationFactory operationFactory,
    IWidgetQueryRepository queryRepository,
    ILogger<WidgetFactory> logger,
    ILogger<IWidget> widgetLogger)
{
    #region Errors

    private static Error FailedToInitializeWidget => Error.Failure("FailedToInitializeWidget", "Failed to initialize widget.");

    private static Error FailedToCreateWidget => Error.Failure("FailedToCreateWidget", "Failed to create widget.");

    private static Error WidgetValidationFailed => Error.Failure("WidgetValidationFailed", "Failed to validate widget.");

    private static Error WidgetNotFound => Error.Failure("WidgetNotFound", "Widget not found.");

    #endregion

    public async Task<Result<IWidget>> Initialize(Operation operation, string name, WidgetType type, JsonObject configuration)
    {
        var widget = new Widget
        {
            OperationId = operation.Id,
            Operation = operation,

            Name = name,
            Type = type,
            Enabled = true,
            Configuration = configuration,
        };

        var createWidgetResult = Create(widget);

        if (createWidgetResult.IsFailure)
        {
            logger.LogError("[Widget Type: {WidgetType}] Failed to initialize new widget.",
                widget.Type);

            return Result<IWidget>.Failure(FailedToInitializeWidget);
        }

        var validationResult = await createWidgetResult.Data.Validate();

        if (validationResult.IsFailure)
        {
            logger.LogError("[Widget: {widget}] [Widget Type: {WidgetType}] Failed to validate new widget.",
                widget.Id,
                widget.Type);

            return Result<IWidget>.Failure(WidgetValidationFailed);
        }

        return Result<IWidget>.Success(createWidgetResult.Data);
    }

    public async Task<Result<IWidget>> Create(Guid widgetId, CancellationToken cancellationToken)
    {
        var widget = await queryRepository.GetWidgetWithOperation(widgetId, cancellationToken);

        if (widget is null)
        {
            logger.LogError("[Widget: {widgetId}] Failed to find widget",
                widgetId);

            return Result<IWidget>.Failure(WidgetNotFound);
        }

        return Create(widget);
    }

    public async Task<Result<List<IWidget>>> Create(List<Guid> widgetIds, CancellationToken cancellationToken)
    {
        if (widgetIds.Count == 0)
            return Result<List<IWidget>>.Success([]);

        var widgetEntities = await queryRepository.GetWidgetsWithOperation(widgetIds, cancellationToken);

        var returnWidgets = new List<IWidget>();

        foreach (var id in widgetIds)
        {
            var widget = widgetEntities.FirstOrDefault(w => w.Id == id);

            if (widget is null)
            {
                logger.LogWarning("[Widget: {widgetId}] Failed to find widget", id);
                returnWidgets.Add(new EmptyWidget());
            }
            else
            {
                var parsedWidget = Create(widget);

                if (parsedWidget.IsFailure)
                {
                    logger.LogError("[Widget: {widget}] [Widget Type: {widgetType}] Failed to create widget.",
                        widget.Id,
                        widget.Type);

                    returnWidgets.Add(new InvalidWidget());
                }

                returnWidgets.Add(parsedWidget.Data);
            }
        }

        return Result<List<IWidget>>.Success(returnWidgets);
    }

    private Result<IWidget> Create(Widget widget)
    {
        try
        {
            if (widget.Operation is null)
            {
                logger.LogError("[Widget: {widget}] [Widget Type: {widgetType}] Operation is null when creating widget.",
                    widget.Id,
                    widget.Type);

                return Result<IWidget>.Failure(FailedToCreateWidget);
            }

            if (widget.Type == WidgetType.Button)
            {
                var buttonConfiguration = JsonSerializer.Deserialize<ButtonWidgetConfiguration>(widget.Configuration)!;

                var buttonWidget = new ButtonWidget(widget, buttonConfiguration, operationFactory);

                return Result<IWidget>.Success(buttonWidget);
            }

            if (widget.Type == WidgetType.Display)
            {
                var displayConfiguration = JsonSerializer.Deserialize<DisplayWidgetConfiguration>(widget.Configuration)!;

                var displayWidget = new DisplayWidget(widget, displayConfiguration);

                return Result<IWidget>.Success(displayWidget);
            }

            if (widget.Type == WidgetType.Slider)
            {
                var sliderConfiguration = JsonSerializer.Deserialize<SliderWidgetConfiguration>(widget.Configuration)!;

                var sliderWidget = new SliderWidget(widget, sliderConfiguration, operationFactory);

                return Result<IWidget>.Success(sliderWidget);
            }

            if (widget.Type == WidgetType.Switch)
            {
                var switchConfiguration = JsonSerializer.Deserialize<SwitchWidgetConfiguration>(widget.Configuration)!;

                var switchWidget = new SwitchWidget(widget, switchConfiguration);

                return Result<IWidget>.Success(switchWidget);
            }

            if (widget.Type == WidgetType.Radio) 
            {
                var radioConfiguration = JsonSerializer.Deserialize<RadioWidgetConfiguration>(widget.Configuration)!;
                var radioWidget = new RadioWidget(widget, radioConfiguration, operationFactory, widgetLogger);
                return Result<IWidget>.Success(radioWidget);
            }

            if (widget.Type == WidgetType.Color)
                return Result<IWidget>.Success(widget.ToColorWidget(widgetLogger));
            
            logger.LogError("[Widget: {widget}] [Widget Type: {widgetType}] Unknown widget type when creating.",
                widget.Id,
                widget.Type);

            return Result<IWidget>.Failure(Error.Failure("UnknownWidgetType", "Unknown widget type."));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[Widget: {widget}] [Widget Type: {widgetType}] Failed to initialize widget.",
                widget.Id,
                widget.Type);

            return Result<IWidget>.Failure(FailedToCreateWidget);
        }
    }
}
