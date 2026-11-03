namespace Senswave.Devices.Application.Widgets.Features.DisplayWidgetsV2;

public sealed class DisplayWidgetsV2Query : IQuery<WidgetsV2Model>
{
    public Guid UserId { get; init; }
    public Guid DeviceId { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
