using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidgets;

internal sealed class DisplayWidgetsHandler(
    IWidgetAccessService accessService,
    IWidgetInterpreter interpreter,
    IWidgetQueryRepository repository) : IQueryHandler<DisplayWidgetsQuery, List<DisplayWidgetModel>>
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
            widgetDisplayModels.Add(result);
        }

        return Result<List<DisplayWidgetModel>>.Success(widgetDisplayModels);
    }
}
