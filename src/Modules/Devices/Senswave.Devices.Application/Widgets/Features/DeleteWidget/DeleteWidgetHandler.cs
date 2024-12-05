using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.DeleteWidget;

public class DeleteWidgetHandler(
    IWidgetAccessService accessService,
    IWidgetCommandRepository commandRepository) : ICommandHandler<DeleteWidgetCommand>
{
    public async Task<Result> Handle(DeleteWidgetCommand request, CancellationToken cancellationToken)
    {
        var isOwner = await accessService.CanManage(request.OwnerId, request.WidgetId, cancellationToken);

        if (!isOwner)
            return Result.Failure(DeleteWidgetErrors.NoAccess);

        var result = await commandRepository.DeleteWidget(request.WidgetId, cancellationToken);

        if (!result)
            return Result.Failure(DeleteWidgetErrors.FailedToRemoveWidget, result.Errors);

        return Result.Success();
    }
}