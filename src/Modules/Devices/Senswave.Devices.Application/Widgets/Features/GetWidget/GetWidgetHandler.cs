using Senswave.Devices.Domain.Devices.Entities.Sharing;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Repositories;

namespace Senswave.Devices.Application.Widgets.Features.GetWidget;

public class GetWidgetHandler(
    IWidgetQueryRepository repository,
    ISharingService sharingService)
    : IQueryHandler<GetWidgetQuery, Widget>
{
    public async Task<IResult<Widget>> Handle(GetWidgetQuery request, CancellationToken cancellationToken)
    {
        var widget = await repository.GetWidget(request.WidgetId, cancellationToken);

        if (widget == null || !await sharingService.CheckPrivilege(widget.Dashboard.DeviceId,
                request.UserId, widget.Dashboard.OwnerId, DeviceSharingType.Get, cancellationToken))
            return Result<Widget>.Failure([GetWidgetErrors.WidgetNotFound]);

        return Result<Widget>.Success(widget);
    }

}