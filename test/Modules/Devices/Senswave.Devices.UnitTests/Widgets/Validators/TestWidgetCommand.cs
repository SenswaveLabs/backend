using Senswave.Abstractions.Commands;
using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Enums;

namespace Senswave.Devices.UnitTests.Widgets.Validators;

public class TestWidgetCommand: ICommand
{
    public string WidgetConfiguration { get; set; } = string.Empty;
    
    public WidgetType WidgetType { get; set; }
}