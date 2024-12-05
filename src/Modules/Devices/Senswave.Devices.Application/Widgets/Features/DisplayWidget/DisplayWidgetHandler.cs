using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidget;

public sealed class DisplayWidgetHandler(
    IWidgetAccessService accessService,
    IWidgetQueryRepository queryRepository,
    IWidgetInterpreter widgetInterpreter) : IQueryHandler<DisplayWidgetQuery, DisplayWidgetModel>
{
    public async Task<Result<DisplayWidgetModel>> Handle(DisplayWidgetQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.WidgetId, cancellationToken);

        if (!canDisplay.IsSuccess)
            return Result<DisplayWidgetModel>.Failure(canDisplay.Errors);

        var widget = await queryRepository.GetWidget(request.WidgetId, cancellationToken);

        if (widget is null)
            return Result<DisplayWidgetModel>.Failure(DisplayWidgetErrors.NotFound);

        var result = await widgetInterpreter.Interpret(widget);

        return Result<DisplayWidgetModel>.Success(result);
    }
}

