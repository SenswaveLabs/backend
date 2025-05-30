using Senswave.Abstractions.Resulting;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Extensions;
using Senswave.Devices.Domain.Widgets.Models;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Invalid;

public class InvalidWidget : IWidget
{
    public Guid OperationId => Guid.Empty;

    public Guid DeviceId => Guid.Empty;

    public List<OperationType> AllowedOperationTypes => [];

    public Result<JsonValue> PreprocessAction(JsonValue incomingValue) => Result<JsonValue>.Failure(Error.Failure("OperationNotImplemented"));

    public Task<DisplayWidgetModel> ToDisplay() => Task.FromResult<DisplayWidgetModel>(new()
    {
        Id = Guid.Empty,

        Name = "Invalid Widget",
        Type = WidgetType.Invalid.FromWidgetType(),
        Enabled = false,

        Configuration = [],
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow
    });

    public Widget ToWidget() => new();

    public Task<Result> Validate() => Task.FromResult(Result.Failure(Error.Failure("InvalidWidget")));
}
