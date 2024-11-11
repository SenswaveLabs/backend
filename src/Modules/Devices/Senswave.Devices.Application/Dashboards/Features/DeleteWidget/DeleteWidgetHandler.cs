using Senswave.Devices.Domain.Dashboards.Repositories;

namespace Senswave.Devices.Application.Dashboards.Features.DeleteWidget;

public class DeleteWidgetHandler(IWidgetQueryRepository queryRepository, 
                                 IWidgetCommandRepository commandRepository) 
                                 : ICommandHandler<DeleteWidgetCommand>
{
    public async Task<IResult> Handle(DeleteWidgetCommand request, CancellationToken cancellationToken)
    {
        // Check if widget with provided Id exists and user has got access to delete it
        var widget = await queryRepository.GetWidget(request.WidgetId, cancellationToken);
        
        if (widget == null || widget.Dashboard.OwnerId != request.OwnerId)
            return Result.Failure([DeleteWidgetErrors.WidgetNotFound]);
        
        /* Deletion of widget does not alter operation and dashboard that does in relation with
           Operation can be shared among few widgets
           Dashboard may contains several widgets */
        await commandRepository.DeleteWidget(widget, cancellationToken);
        return Result.Success();
    }
}