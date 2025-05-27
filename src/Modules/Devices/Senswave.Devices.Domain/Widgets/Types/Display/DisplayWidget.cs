using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Operations.Factory;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Display;

public sealed class DisplayWidget(
    Widget widget,
    DisplayWidgetConfiguration configuration,
    OperationFactory operationFactory) : BaseWidget(widget)
{
    public override DisplayWidgetConfiguration Configuration => configuration;

    public override List<OperationType> AllowedOperationTypes => [
        OperationType.IntegerValue,
        OperationType.NumberValue,
        OperationType.TextValue
    ];

    public override Result<JsonNode> PreprocessAction(JsonNode incomingValue)
    {
        return Result<JsonNode>.Failure(ActionIsNotSupported);
    }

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
            Id = _widget.Id,

            Name = _widget.Name,
            Enabled = _widget.Enabled,
            Type = _widget.Type.FromWidgetType(),

            Configuration = configuration,
        
            CreatedAtUtc = _widget.CreatedAtUtc,
            UpdatedAtUtc = _widget.UpdatedAtUtc,
        };

        return Task.FromResult(displayWidgetModel);
    }

    public override Widget ToWidget()
    {
        _widget.Configuration = new JsonObject
        {
            ["unit"] = Configuration.Unit
        };

        return _widget;
    }

    public override async Task<Result> Validate()
    {
        if (!AllowedOperationTypes.Contains(_operation.Type))
            return Result.Failure(OperationTypeNotSupported);

        var validator = new DisplayWidgetValidator();

        var validationResult = await validator.ValidateAsync(this);

        if (!validationResult.IsValid)
            return validationResult.ToResult();

        var factoryResult = operationFactory.Create(_operation);

        if (factoryResult.IsFailure)
            return Result.Failure(factoryResult.Errors);

        return Result.Success();
    }
}
