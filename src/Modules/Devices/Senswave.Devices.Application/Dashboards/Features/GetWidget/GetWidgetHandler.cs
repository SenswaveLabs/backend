using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;
using Senswave.Devices.Domain.Devices.Entities.Sharing;
using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Devices.Services;

namespace Senswave.Devices.Application.Dashboards.Features.GetWidget;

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