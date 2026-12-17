using Senswave.Devices.Domain.Widgets.Availability;

namespace Senswave.Devices.Application.Widgets.Features.GetWidgetTypesForOperation;

public class GetWidgetTypesForOperationQuery : IQuery<List<WidgetTypeAvailability>>
{
    public Guid UserId { get; set; }

    public Guid OperationId { get; set; }
}
