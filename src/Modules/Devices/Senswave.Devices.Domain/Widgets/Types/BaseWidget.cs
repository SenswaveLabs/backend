using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types;

public abstract class BaseWidget(Widget widget) : IWidget
{
    #region 

    protected static Error OperationTypeNotSupported = Error.Validation("OperationTypeNotSupported", "Operation type is not supported by this widget.");

    #endregion

    protected readonly Widget _widget = widget;

    public string Name => _widget.Name;

    public WidgetType Type => _widget.Type;

    public Guid DeviceId => _widget.Operation.DeviceId;

    public Guid OperationId => _widget.OperationId;

    public OperationType OperationType => _widget.Operation.Type;

    public abstract List<OperationType> AllowedOperationTypes { get; }

    public abstract Task<Result> Validate(Operation operation);

    public abstract JsonNode PreprocesValueForAction(JsonNode incomingValue);

    public abstract JsonObject ToDisplay(Operation operation);

    public abstract Widget ToWidget();
}
