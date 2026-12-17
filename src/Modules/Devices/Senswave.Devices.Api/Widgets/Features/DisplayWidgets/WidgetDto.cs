namespace Senswave.Devices.Api.Widgets.Features.DisplayWidgets;

internal sealed class WidgetDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;
}
