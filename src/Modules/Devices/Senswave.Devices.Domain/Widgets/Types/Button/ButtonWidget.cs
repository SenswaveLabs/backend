using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Entities;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Button;

public sealed class ButtonWidget(
    Widget widget,
    ButtonWidgetConfiguration configuration) : BaseWidget(widget)
{
    public ButtonWidgetConfiguration Configuration => configuration;

    public override List<OperationType> AllowedOperationTypes => [
        OperationType.BooleanValue,
        OperationType.IntegerValue,
        OperationType.TextValue,
        OperationType.NumberValue
    ];

    public override async Task<Result> Validate(Operation operation)
    {
        if (!AllowedOperationTypes.Contains(operation.Type))
            return Result.Failure(OperationTypeNotSupported);

        var validator = new ButtonWidgetValidator();

        var validationResult = await validator.ValidateAsync(this);

        //TODO: Fix - value should be verified with Integer range for example ! ? Inject Implemented value or use AsIntegerValue()??

        if (!validationResult.IsValid)
            return validationResult.ToResult();
        
        return Result.Success();
    }

    public override JsonNode PreprocesValueForAction(JsonNode value) => configuration.Value;
    
    public override JsonObject ToDisplay(Operation operation) => [];

    public override Widget ToWidget()
    {
        _widget.Configuration = new JsonObject
        {
            ["value"] = Configuration.Value
        };

        return _widget;
    }
}
