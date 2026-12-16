using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Operations.Types;
using Senswave.Devices.Domain.Operations.Types.Characteristics.Range;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Types.Button;
using Senswave.Devices.Domain.Widgets.Types.Color;
using Senswave.Devices.Domain.Widgets.Types.Display;
using Senswave.Devices.Domain.Widgets.Types.Radio;
using Senswave.Devices.Domain.Widgets.Types.Slider;
using Senswave.Devices.Domain.Widgets.Types.Switch;
using Senswave.Devices.Domain.Widgets.Types.TimeSeriesGraph;

namespace Senswave.Devices.Domain.Widgets.Availability;

/// <summary>
/// Resolves which widget types can be created for an operation and why others can not.
/// </summary>
public static class WidgetTypeAvailabilityResolver
{
    public static Error OperationTypeNotSupported(OperationType type) => Error.Validation(
        "OperationTypeNotSupported",
        $"Widget type does not support operation type '{type}'.");

    public static Error RangeCharacteristicMissing => Error.Validation(
        "RangeCharacteristicMissing",
        "Operation does not provide range characteristic.");

    private static readonly List<(WidgetType Type, IReadOnlyList<OperationType> SupportedOperationTypes)> WidgetTypes =
    [
        (WidgetType.Button, ButtonWidget.SupportedOperationTypes),
        (WidgetType.Switch, SwitchWidget.SupportedOperationTypes),
        (WidgetType.Radio, RadioWidget.SupportedOperationTypes),
        (WidgetType.Slider, SliderWidget.SupportedOperationTypes),
        (WidgetType.Color, ColorWidget.SupportedOperationTypes),
        (WidgetType.TimeSeriesGraph, TimeSeriesGraphWidget.SupportedOperationTypes),
        (WidgetType.Display, DisplayWidget.SupportedOperationTypes),
    ];

    public static List<WidgetTypeAvailability> Resolve(IOperation operation) =>
        WidgetTypes
            .Select(widget => new WidgetTypeAvailability
            {
                Type = widget.Type,
                UnavailabilityReasons = FindReasons(widget.Type, widget.SupportedOperationTypes, operation)
            })
            .ToList();

    private static List<Error> FindReasons(WidgetType type, IReadOnlyList<OperationType> supportedOperationTypes, IOperation operation)
    {
        if (!supportedOperationTypes.Contains(operation.Type))
            return [OperationTypeNotSupported(operation.Type)];

        return type switch
        {
            WidgetType.Slider => FindRangeReasons(operation),
            _ => []
        };
    }

    private static List<Error> FindRangeReasons(IOperation operation)
    {
        if (operation is not IRangeCharacteristic rangeCharacteristic)
            return [RangeCharacteristicMissing];

        var rangeResult = rangeCharacteristic.ValidateRange();

        return rangeResult.IsFailure ? [.. rangeResult.Errors] : [];
    }
}
