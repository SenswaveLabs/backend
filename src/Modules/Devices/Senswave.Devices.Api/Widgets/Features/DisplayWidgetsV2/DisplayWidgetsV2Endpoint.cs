using Senswave.Devices.Application.Widgets.Features.DisplayWidgetsV2;
using Senswave.Devices.Domain.Operations.Extensions;
using Senswave.Devices.Domain.Widgets.Extensions;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Widgets.Features.DisplayWidgetsV2;

internal sealed class DisplayWidgetsV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/widgets/display", DisplayWidgets)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.WidgetsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<DisplayWidgetsV2Response>(200);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private static async Task<IResult> DisplayWidgets([FromQuery] Guid deviceId, [FromQuery] int? page, [FromQuery] int? pageSize, IMediator mediator, IRequestContext context)
    {
        var requestedPage = page ?? 1;
        var requestedPageSize = pageSize ?? 20;
        if (requestedPage < 1 || requestedPageSize is < 1 or > 100)
            return Results.BadRequest();

        var result = await mediator.Send(new DisplayWidgetsV2Query { UserId = context.UserId, DeviceId = deviceId, Page = requestedPage, PageSize = requestedPageSize });
        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.Ok(new DisplayWidgetsV2Response
        {
            Items = result.Data.Items.Select(widget => new WidgetV2Dto
            {
                Id = widget.Id,
                OperationId = widget.OperationId,
                OperationName = widget.OperationName,
                OperationType = widget.OperationType.FromOperationType(),
                Name = widget.Name,
                Type = widget.Type.FromWidgetType(),
                Enabled = widget.Enabled,
                Configuration = widget.Configuration
            }).ToList(),
            Page = result.Data.Page,
            PageSize = result.Data.PageSize,
            TotalCount = result.Data.TotalCount,
            CanAct = result.Data.CanAct,
            CanManage = result.Data.CanManage,
            IsOwner = result.Data.IsOwner
        });
    }
}

internal sealed class DisplayWidgetsV2Response
{
    public List<WidgetV2Dto> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public bool CanAct { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
}

internal sealed class WidgetV2Dto
{
    public Guid Id { get; init; }
    public Guid OperationId { get; init; }
    public string OperationName { get; init; } = string.Empty;
    public string OperationType { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public bool Enabled { get; init; }
    public JsonObject Configuration { get; init; } = [];
}
