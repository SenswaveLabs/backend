namespace Senswave.Devices.Domain.Widgets.Enums;

public enum WidgetType
{
    Invalid = -2,
    Empty = -1,

    Button = 1,
    ValueDisplay = 2,
    TextSender = 3,
    RadioButton = 4,
    Switch = 5,

    // GOLDEN
    Slider = 6,
    ColorPicker = 7,
    Chart = 8,
    Condition = 9,
    State = 10,
    NumberSender = 11,
}
