using Senswave.Devices.Domain.Widgets.Entities;
using Senswave.Devices.Domain.Widgets.Factory;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.CreateWidget;

public class CreateWidgetHandler(
    WidgetFactory factory,
    IWidgetAccessService widgetAccessService,
    IWidgetCommandRepository repository) : ICommandHandler<CreateWidgetCommand, Widget>
{
    public async Task<Result<Widget>> Handle(CreateWidgetCommand request, CancellationToken cancellationToken)
    {
        var operation = await repository.GetOperationWithDevice(request.OperationId, cancellationToken);

        if (operation == null)
            return Result<Widget>.Failure(CreateWidgetErrors.OperationNotFound);
        
        var canManage = await widgetAccessService.CanManageDevice(request.UserId, operation.DeviceId, cancellationToken);

        if (!canManage)
            return Result<Widget>.Failure(canManage.Errors);

        var nameUsed = await repository.WidgetNameUsed(request.OperationId, request.Name, cancellationToken);

        if (nameUsed)
            return Result<Widget>.Failure(CreateWidgetErrors.WidgetNameAlreadyUsed);

        //TODO: Redis lock ?

        var widgetResult = await factory.Initialize(operation, request.Name, request.Type, request.Configuration);

        if (widgetResult.IsFailure)
            return Result<Widget>.Failure(widgetResult.Errors);

        var widget = widgetResult.Data.ToWidget();

        var result = await repository.CreateWidget(widget, cancellationToken);

        if (!result.IsSuccess)
            return Result<Widget>.Failure(CreateWidgetErrors.FailedToSaveWidget, result.Errors);

        return Result<Widget>.Success(widget);
    }
}