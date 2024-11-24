using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidget;

public sealed class DisplayWidgetHandler(
    IWidgetQueryRepository queryRepository,
    IWidgetInterpreter widgetInterpreter,
    ILogger<DisplayWidgetHandler> logger) : IQueryHandler<DisplayWidgetQuery, DisplayWidgetModel>
{
    public async Task<Result<DisplayWidgetModel>> Handle(DisplayWidgetQuery request, CancellationToken cancellationToken)
    {
        var widget = await queryRepository.GetWidget(request.UserId, request.WidgetId, cancellationToken);

        if (widget is null)
            return Result<DisplayWidgetModel>.Failure(DisplayWidgetErrors.NotFound);

        var modelResult = await widgetInterpreter.Interpret(widget);

        if (modelResult.IsSuccess)
            return Result<DisplayWidgetModel>.Success(modelResult.Data);

        logger.LogError("[Widget: {widgetId}] Failed to interpret widget.", request.WidgetId);

        return Result<DisplayWidgetModel>.Failure(modelResult.Errors);
    }
}

