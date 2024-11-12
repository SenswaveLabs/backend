namespace Senswave.Devices.Domain.Dashboards.Enums;

public enum WidgetType
{
    Invalid = -2,
    Empty = -1,

    Button = 0,
    ValueDisplay = 1,
    TextSender = 2,
    RadioButton = 3,
    Switch = 4,

    // GOLDEN
    Slider = 5,
    ColorPicker = 6,
    Chart = 7,
    Condition = 8,
    State = 9,
    NumberSender = 10,
}
