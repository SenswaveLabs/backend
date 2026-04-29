using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;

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
                _widgetEntity.Id,
                _widgetEntity.Type);

            return validationResult;
        }

        var factoryResult = operationFactory.Create(_operation);

        if (factoryResult.IsFailure)
        {
            logger.LogError("[Widget: {widgetId}] [WidgetType: {widgetType}] Failed to create operation.",
                _widgetEntity.Id,
                _widgetEntity.Type);

            return Result.Failure(factoryResult.Errors);
        }

        var isValueCompliant = await factoryResult.Data.IsValueCompliant(Configuration.Value);

        if (!isValueCompliant)
        {
            logger.LogError(" [Widget: {widgetId}] [WidgetType: {widgetType}] Value '{value}' is not compliant with operation type '{operationType}'.",
                _widgetEntity.Id,
                _widgetEntity.Type,
                Configuration.Value,
                _operation.Type);

            return Result.Failure(BaseWidgetErrors.ValueIsNotCompliantWithOperation);
        }

        return Result.Success();
    }

    public override Result<JsonValue> PreprocessAction(JsonValue value)
    {
        if (!_widgetEntity.Enabled)
        {
            logger.LogWarning("[Widget {WidgetId}] Widget is not enabled.", _widgetEntity.Id);
            return Result<JsonValue>.Failure(BaseWidgetErrors.WidgetIsNotEnabled);
        }

        return Result<JsonValue>.Success(configuration.Value);
    }

    public override Task<DisplayWidgetModel> ToDisplay() => Task.FromResult(new DisplayWidgetModel
    {
        Id = _widgetEntity.Id,
        Name = _widgetEntity.Name,
        Enabled = _widgetEntity.Enabled,
        Type = _widgetEntity.Type.FromWidgetType(),

        Configuration = [],

        CreatedAtUtc = _widgetEntity.CreatedAtUtc,
        UpdatedAtUtc = _widgetEntity.UpdatedAtUtc,
    });


    public override Widget ToWidget()
    {
        _widgetEntity.Configuration = new JsonObject
        {
            ["value"] = Configuration.Value
        };

        return _widgetEntity;
    }
}
