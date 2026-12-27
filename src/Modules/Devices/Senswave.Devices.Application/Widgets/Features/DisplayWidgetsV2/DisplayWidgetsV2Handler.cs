using Senswave.Devices.Application.Devices.Services;
using Senswave.Devices.Domain.Devices.Services;
using Senswave.Devices.Domain.Widgets.Repositories;

namespace Senswave.Devices.Application.Widgets.Features.DisplayWidgetsV2;

internal sealed class DisplayWidgetsV2Handler(
    IDeviceAccessService accessService,
    IWidgetQueryRepository repository) : IQueryHandler<DisplayWidgetsV2Query, WidgetsV2Model>
{
    public async Task<Result<WidgetsV2Model>> Handle(DisplayWidgetsV2Query request, CancellationToken cancellationToken)
    {
        var access = await accessService.GetAccessLevel(request.UserId, request.DeviceId, cancellationToken);
        if (!access.CanDisplay())
            return Result<WidgetsV2Model>.Failure(DeviceAccessErrors.DeviceNotFound);

        var operations = await repository.GetOperationWithWidgets(request.DeviceId, cancellationToken);
        var allWidgets = operations.SelectMany(operation => operation.Widgets.Select(widget => new WidgetV2Model
        {
            Id = widget.Id,
            OperationId = operation.Id,
            OperationName = operation.Name,
            OperationType = operation.Type,
            Name = widget.Name,
            Type = widget.Type,
            Enabled = widget.Enabled,
            Configuration = widget.Configuration
        })).OrderBy(widget => widget.Name).ThenBy(widget => widget.Id).ToList();

        return Result<WidgetsV2Model>.Success(new WidgetsV2Model
        {
            Items = allWidgets.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList(),
            Operations = [.. operations
                .OrderBy(operation => operation.Name)
                .ThenBy(operation => operation.Id)
                .Select(operation => new WidgetOperationV2Model
                {
                    Id = operation.Id,
                    Name = operation.Name,
                    Type = operation.Type
                })],
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = allWidgets.Count,
            Access = access
        });
    }
}
