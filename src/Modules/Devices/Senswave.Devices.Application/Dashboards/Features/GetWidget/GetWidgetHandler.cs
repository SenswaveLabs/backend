using Senswave.Devices.Domain.Dashboards.Entities;
using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Application.Dashboards.Features.GetWidget;

public class GetWidgetHandler(IWidgetQueryRepository repository): IQueryHandler<GetWidgetQuery, Widget>
{
    public async Task<IResult<Widget>> Handle(GetWidgetQuery request, CancellationToken cancellationToken)
    {
        var widget = await repository.GetWidget(request.UserId, request.WidgetId, cancellationToken);

        if (widget == null)
        {
            return Result<Widget>.Failure([GetWidgetErrors.WidgetNotFound]);
        }

        return Result<Widget>.Success(widget);
    }
}