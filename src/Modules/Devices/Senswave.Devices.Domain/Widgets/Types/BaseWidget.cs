using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types;

public abstract class BaseWidget(Widget widget) : IWidget
{
    protected static Error OperationTypeNotSupported = Error.Validation("OperationTypeNotSupported", "Operation type is not supported by this widget.");

    protected static Error OperationIsNotEnabled = Error.Validation("OperationIsNotEnabled", "Operation is not enabled for making actions.");

    protected static Error ValueIsNotCompliantWithOperation = Error.Validation("ValueNotCompliant", "Provided value is not compliant with operation.");

    protected readonly Widget _widget = widget;

    protected readonly Operation _operation = widget.Operation;

    public string Name => _widget.Name;

    public WidgetType Type => _widget.Type;

    public Guid DeviceId => _widget.Operation.DeviceId;

    public Guid OperationId => _widget.OperationId;

    public OperationType OperationType => _widget.Operation.Type;

    public abstract List<OperationType> AllowedOperationTypes { get; }

    public abstract Task<Result> Validate();

    public abstract Result<JsonNode> PreprocessAction(JsonNode incomingValue);

    public abstract DisplayWidgetModel ToDisplay();

    public abstract Widget ToWidget();
}
