using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public sealed class ButtonWidget(
    Widget widget,
    ButtonWidgetConfiguration configuration,
    OperationFactory operationFactory) : BaseWidget(widget)
{
    public ButtonWidgetConfiguration Configuration => configuration;

    public override List<OperationType> AllowedOperationTypes => [
        OperationType.BooleanValue,
        OperationType.IntegerValue,
        OperationType.NumberValue,
        OperationType.TextValue
    ];

    public override async Task<Result> Validate()
    {
        if (!AllowedOperationTypes.Contains(_operation.Type))
            return Result.Failure(OperationTypeNotSupported);

        var validator = new ButtonWidgetValidator();

        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult();

        var factoryResult = operationFactory.Create(_operation);

        if (factoryResult.IsFailure)
            return Result.Failure(factoryResult.Errors);

        var isValueCompliant = await factoryResult.Data.IsValueCompliant(Configuration.Value);

        if (!isValueCompliant)
            return Result.Failure(ValueIsNotCompliantWithOperation);

        return Result.Success();
    }

    public override Result<JsonNode> PreprocessAction(JsonNode value)
    {
        if (!_widget.Enabled)
            return Result<JsonNode>.Failure(OperationIsNotEnabled);

        return Result<JsonNode>.Success(configuration.Value);
    }
    
    public override DisplayWidgetModel ToDisplay() => new()
    {
        Id = _widget.Id,
        Name = _widget.Name,
        Enabled = _widget.Enabled,
        Type = _widget.Type.FromWidgetType(),

        Configuration = [],

        CreatedAtUtc = _widget.CreatedAtUtc,
        UpdatedAtUtc = _widget.UpdatedAtUtc,
    };


    public override Widget ToWidget()
    {
        _widget.Configuration = new JsonObject
        {
            ["value"] = Configuration.Value
        };

        return _widget;
    }
}
