using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.GetWidgets;

internal sealed class DisplayWidgetsHandler(
    IWidgetInterpreter interpreter, 
    IWidgetQueryRepository repository) : IQueryHandler<DisplayWidgetsQuery, List<DisplayWidgetModel>>
{
    public async Task<Result<List<DisplayWidgetModel>>> Handle(DisplayWidgetsQuery request, CancellationToken cancellationToken)
    {
        var widgets = await repository.GetWidgets(request.DashboardId, request.UserId, cancellationToken);

        if (widgets.Count == 0)
            return Result<List<DisplayWidgetModel>>.Failure(DisplayWidgetsErrors.WidgetsNotFound);

        var widgetDisplayModels = new List<DisplayWidgetModel>();

        foreach (var widget in widgets)
        {
            var result = await interpreter.Interpret(widget);

            widgetDisplayModels.Add(result.Data);
        }

        return Result<List<DisplayWidgetModel>>.Success(widgetDisplayModels);
    }
}
