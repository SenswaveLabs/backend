using Senswave.Devices.Domain.Operations.Repositories;
using Senswave.Devices.Domain.Widgets.Enums;
using Senswave.Devices.Domain.Widgets.Repositories;
using Senswave.Devices.Domain.Widgets.Services;

namespace Senswave.Devices.Application.Widgets.Features.GetWidgetValues;

public class GetWidgetValuesHandler(
    IWidgetAccessService accessService,
    IWidgetQueryRepository widgetRepository,
    IOperationQueryRepository operationRepository,
    ILogger<GetWidgetValuesHandler> logger) : IQueryHandler<GetWidgetValuesQuery, WidgetValuesModel>
{
    public async Task<Result<WidgetValuesModel>> Handle(GetWidgetValuesQuery request, CancellationToken cancellationToken)
    {
        var canDisplay = await accessService.CanDisplay(request.UserId, request.WidgetId, cancellationToken);

        if (canDisplay.IsFailure)
            return Result<WidgetValuesModel>.Failure(canDisplay.Errors);

        var widget = await widgetRepository.GetWidgetWithOperation(request.WidgetId, cancellationToken);

        if (widget is null)
            return Result<WidgetValuesModel>.Failure(GetWidgetValuesErrors.WidgetNotFound);

        if (widget.Type != WidgetType.TimeSeriesGraph)
            return Result<WidgetValuesModel>.Failure(GetWidgetValuesErrors.WidgetTypeNotSupported);

        var values = await operationRepository.GetValues(widget.OperationId, request.Page, request.PageSize, cancellationToken);
        var totalCount = await operationRepository.CountValues(widget.OperationId, cancellationToken);

        logger.LogInformation("[WidgetId: {WidgetId}] [Count: {Count}] Values retrieved.",
            request.WidgetId,
            values.Count);

        return Result<WidgetValuesModel>.Success(new WidgetValuesModel
        {
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = totalCount,
            Values = values
        });
    }
}
