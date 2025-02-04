using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidget;

public sealed class DisplayWidgetHandler(
    IWidgetAccessService accessService,
    IWidgetInterpreter widgetInterpreter) : IQueryHandler<DisplayWidgetQuery, DisplayWidgetModel>
{
    public async Task<Result<DisplayWidgetModel>> Handle(DisplayWidgetQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.WidgetId, cancellationToken);

        if (!canDisplay.IsSuccess)
            return Result<DisplayWidgetModel>.Failure(canDisplay.Errors);

        var result = await widgetInterpreter.Interpret(request.WidgetId, cancellationToken);

        return result;
    }
}

