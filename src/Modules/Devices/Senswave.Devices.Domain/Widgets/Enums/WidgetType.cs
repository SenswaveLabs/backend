namespace Senswave.Devices.Domain.Widgets.Enums;

public enum WidgetType
{
    Invalid = -1,
    Empty = 0,

    Button = 1,
    Display = 100,
    Slider = 6,
    Switch = 5,

    // Old
    ValueDisplay = 2,
    TextSender = 3,
    RadioButton = 4,
    ColorPicker = 7,
    Chart = 8,
    Condition = 9,
    State = 10,
    NumberSender = 11,
}
