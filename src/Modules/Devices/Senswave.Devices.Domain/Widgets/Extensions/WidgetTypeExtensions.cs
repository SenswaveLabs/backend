using Senswave.Devices.Domain.Widgets.Enums;

namespace Senswave.Devices.Domain.Widgets.Extensions;

public static class WidgetTypeExtensions
{
    public static WidgetType ToWidgetType(this string type) => type.ToLowerInvariant() switch
    {
        "button" => WidgetType.Button,
        "display" => WidgetType.Display,
        "slider" => WidgetType.Slider,
        "switch" => WidgetType.Switch,

        "textsender" => WidgetType.TextSender,
        "radiobutton" => WidgetType.RadioButton,
        "colorpicker" => WidgetType.ColorPicker,
        "chart" => WidgetType.Chart,
        "condition" => WidgetType.Condition,
        "state" => WidgetType.State,
        "numbersender" => WidgetType.NumberSender,
        "" => WidgetType.Empty,
        _ => WidgetType.Invalid
    };

    public static string FromWidgetType(this WidgetType type) => type switch
    {
        WidgetType.Button => "Button",
        WidgetType.Display => "Display",
        WidgetType.Slider => "Slider",
        WidgetType.Switch => "Switch",

        WidgetType.TextSender => "TextSender",
        WidgetType.RadioButton => "RadioButton",
        WidgetType.ColorPicker => "ColorPicker",
        WidgetType.Chart => "Chart",
        WidgetType.Condition => "Condition",
        WidgetType.State => "State",
        WidgetType.NumberSender => "NumberSender",
        _ => ""
    };
}
