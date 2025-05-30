using FluentValidation;
using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Base;

public abstract class BaseWidget(Widget widget) : IWidget
{
    #region Base Errors

    protected Error OperationTypeNotSupported = Error.Validation("OperationTypeNotSupported", "Operation type is not supported by this widget.");

    protected Error OperationIsNotEnabled = Error.Validation("OperationIsNotEnabled", "Operation is not enabled for making actions.");

    protected Error ValueIsNotCompliantWithOperation = Error.Validation("ValueNotCompliant", "Provided value is not compliant with operation.");

    protected Error ActionIsNotSupported = Error.Failure("ActionIsNotSupported", "This widget can not execute any action.");

    #endregion

    #region Properties

    protected readonly Widget _widget = widget;

    protected readonly Operation _operation = widget.Operation;

    public string Name => _widget.Name;

    public WidgetType Type => _widget.Type;

    public Guid DeviceId => _widget.Operation.DeviceId;

    public Guid OperationId => _widget.OperationId;

    public OperationType OperationType => _widget.Operation.Type;

    #endregion

    public abstract List<OperationType> AllowedOperationTypes { get; }

    public abstract IWidgetConfiguration Configuration { get; }

    public abstract Task<Result> Validate();

    public abstract Result<JsonValue> PreprocessAction(JsonValue incomingValue);

    public abstract Task<DisplayWidgetModel> ToDisplay();

    public abstract Widget ToWidget();

    #region Protected

    protected async Task<Result> ValidateInternal<T, TValidator>()
       where TValidator : AbstractValidator<T>, new()
       where T : BaseWidget
    {
        if (!AllowedOperationTypes.Contains(_operation.Type))
            return Result.Failure(OperationTypeNotSupported);

        var validator = new TValidator();

        var validationResult = await validator.ValidateAsync((T)this);

        if (!validationResult.IsValid)
            return validationResult.ToResult();

        return Result.Success();
    }
   
    #endregion
}
