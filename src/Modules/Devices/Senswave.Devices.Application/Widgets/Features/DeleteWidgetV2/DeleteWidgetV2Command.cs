namespace Senswave.Devices.Application.Widgets.Features.DeleteWidgetV2;

public class DeleteWidgetV2Command : ICommand
{
    public Guid UserId { get; set; } = Guid.Empty;

    public Guid WidgetId { get; set; } = Guid.Empty;
}
