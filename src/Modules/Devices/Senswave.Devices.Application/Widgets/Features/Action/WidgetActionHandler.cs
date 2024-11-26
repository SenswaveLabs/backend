using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.Action;

public sealed class WidgetActionHandler(
    IWidgetCommandRepository repository,
    IWidgetService service,
    IWidgetInterpreter interpreter,
    ILogger<WidgetActionHandler> logger) : ICommandHandler<WidgetActionCommand, DisplayWidgetModel>
{
    public async Task<Result<DisplayWidgetModel>> Handle(WidgetActionCommand request, CancellationToken cancellationToken)
    {
        var widget = await repository.GetWidget(request.UserId, request.WidgetId, cancellationToken);

        if (widget is null)
            return Result<DisplayWidgetModel>.Failure([WidgetActionErrors.WidgetNotFound]);

        if (widget.Operation is null)
        {
            logger.LogWarning("[Widget: {widgetId}] Widget has no operation however tried to act.", request.WidgetId);
            return Result<DisplayWidgetModel>.Failure(WidgetActionErrors.WidgetHasNoOperation);
        }

        var sendingResult = await service.Action(widget.Dashboard.DeviceId, request.WidgetId, widget.Operation.Id, request.Value, cancellationToken);

        if (!sendingResult)
        {
            logger.LogWarning("[Widget: {widgetId}] Failed to send information to widget.", request.WidgetId);
            return Result<DisplayWidgetModel>.Failure(sendingResult.Errors);
        }

        return await interpreter.Interpret(request.WidgetId, cancellationToken);
    }
}
