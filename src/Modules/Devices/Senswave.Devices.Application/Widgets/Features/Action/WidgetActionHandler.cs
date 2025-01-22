using Microsoft.Extensions.Logging;
using Senswave.Devices.Domain.Widgets.Models;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.Action;

public sealed class WidgetActionHandler(
    IWidgetAccessService accessService,
    IWidgetQueryRepository repository,
    IWidgetActionService service,
    IWidgetInterpreter interpreter,
    ILogger<WidgetActionHandler> logger) : ICommandHandler<WidgetActionCommand, DisplayWidgetModel>
{
    public async Task<Result<DisplayWidgetModel>> Handle(WidgetActionCommand request, CancellationToken cancellationToken)
    {
        var canAct = await accessService.CanAct(request.UserId, request.WidgetId, cancellationToken);

        if (!canAct)
            return Result<DisplayWidgetModel>.Failure(canAct.Errors);

        var widget = await repository.GetWidget(request.WidgetId, cancellationToken);

        if (widget is null)
            return Result<DisplayWidgetModel>.Failure([WidgetActionErrors.WidgetNotFound]);

        var sendingResult = await service.Action(widget.Dashboard.DeviceId, request.WidgetId, widget.Operation.Id, request.Value, cancellationToken);

        if (!sendingResult)
        {
            logger.LogWarning("[Widget: {widgetId}] Failed to send information to widget.", request.WidgetId);
            return Result<DisplayWidgetModel>.Failure(sendingResult.Errors);
        }

        return await interpreter.Interpret(request.WidgetId, cancellationToken);
    }
}
