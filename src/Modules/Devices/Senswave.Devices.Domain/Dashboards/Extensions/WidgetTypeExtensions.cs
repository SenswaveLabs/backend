using Senswave.Devices.Domain.Dashboards.Enums;

namespace Senswave.Devices.Domain.Dashboards.Extensions;

public static class WidgetTypeExtensions
{
    public static WidgetType ToWidgetType(this string type) => type switch
    {
        "Button" => WidgetType.Button,
        "ValueDisplay" => WidgetType.ValueDisplay,
        "TextSender" => WidgetType.TextSender,
        "RadioButton" => WidgetType.RadioButton,
        "Switch" => WidgetType.Switch,
        "Slider" => WidgetType.Slider,
        "ColorPicker" => WidgetType.ColorPicker,
        "Chart" => WidgetType.Chart,
        "Condition" => WidgetType.Condition,
        "State" => WidgetType.State,
        "NumberSender" => WidgetType.NumberSender,
        "" => WidgetType.Empty,
        _ => WidgetType.Invalid
    };

    public static string FromWidgetType(this WidgetType type) => type switch
    {
        WidgetType.Button => "Button",
        WidgetType.ValueDisplay => "ValueDisplay",
        WidgetType.TextSender => "TextSender",
        WidgetType.RadioButton => "RadioButton",
        WidgetType.Switch => "Switch",
        WidgetType.Slider => "Slider",
        WidgetType.ColorPicker => "ColorPicker",
        WidgetType.Chart => "Chart",
        WidgetType.Condition => "Condition",
        WidgetType.State => "State",
        WidgetType.NumberSender => "NumberSender",
        _ => ""
    };
}
