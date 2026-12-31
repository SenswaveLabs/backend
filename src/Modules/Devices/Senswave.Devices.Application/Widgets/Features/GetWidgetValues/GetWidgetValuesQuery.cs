namespace Senswave.Devices.Application.Widgets.Features.GetWidgetValues;

public class GetWidgetValuesQuery : IQuery<WidgetValuesModel>
{
    public Guid UserId { get; set; }

    public Guid WidgetId { get; set; }

    public int Page { get; set; }

    public int PageSize { get; set; }
}
