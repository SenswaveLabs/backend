using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Entities;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types;

public interface IWidget
{
    Guid OperationId { get; }

    Guid DeviceId { get; }

    List<OperationType> AllowedOperationTypes { get; }

    Task<Result> Validate(Operation operation);

    JsonNode PreprocesValueForAction(JsonNode incomingValue);

    JsonObject ToDisplay(Operation operation);

    Widget ToWidget();
}
