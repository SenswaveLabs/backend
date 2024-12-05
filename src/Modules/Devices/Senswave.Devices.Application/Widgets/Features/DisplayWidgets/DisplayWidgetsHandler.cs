using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidgets;

internal sealed class DisplayWidgetsHandler(
    IWidgetAccessService accessService,
    IWidgetInterpreter interpreter,
    IWidgetQueryRepository repository,
    ILogger<DisplayWidgetsHandler> logger) : IQueryHandler<DisplayWidgetsQuery, List<DisplayWidgetModel>>
{
    public async Task<Result<List<DisplayWidgetModel>>> Handle(DisplayWidgetsQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplayDashboard(request.UserId, request.DashboardId, cancellationToken);

        if (!canDisplay)
            return Result<List<DisplayWidgetModel>>.Failure(canDisplay.Errors);

        var widgets = await repository.GetWidgets(request.DashboardId, cancellationToken);

        if (widgets.Count == 0)
            return Result<List<DisplayWidgetModel>>.Failure(DisplayWidgetsErrors.WidgetsNotFound);

        var widgetDisplayModels = new List<DisplayWidgetModel>();

        foreach (var widget in widgets)
        {
            var result = await interpreter.Interpret(widget);

            if (result)
                widgetDisplayModels.Add(result.Data);
            else
            {
                logger.LogCritical("[Widget: {widgetId}] Failed to interpret widget.", widget.Id);
                return Result<List<DisplayWidgetModel>>.Failure(result.Errors);
            }
        }

        return Result<List<DisplayWidgetModel>>.Success(widgetDisplayModels);
    }
}
