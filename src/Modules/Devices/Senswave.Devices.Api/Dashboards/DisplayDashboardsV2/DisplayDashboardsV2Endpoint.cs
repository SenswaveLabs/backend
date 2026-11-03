using Senswave.Devices.Application.Dashboards.Features.DisplayDashboardsV2;
using Senswave.Devices.Domain.Dashboards.Extensions;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Api.Dashboards.DisplayDashboardsV2;

internal sealed class DisplayDashboardsV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("devices/dashboards/display", DisplayDashboards)
            .MapToApiVersion(2)
            .WithTags(DevicesModule.DashboardsTag)
            .WithGroupName(DevicesModule.GroupName)
            .Produces<DisplayDashboardsV2Response>(200);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private static async Task<IResult> DisplayDashboards([FromQuery] Guid deviceId, [FromQuery] int? page, [FromQuery] int? pageSize, IMediator mediator, IRequestContext context)
    {
        var requestedPage = page ?? 1;
        var requestedPageSize = pageSize ?? 20;
        if (requestedPage < 1 || requestedPageSize is < 1 or > 100)
            return Results.BadRequest();

        var result = await mediator.Send(new DisplayDashboardsV2Query { UserId = context.UserId, DeviceId = deviceId, Page = requestedPage, PageSize = requestedPageSize });
        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.Ok(new DisplayDashboardsV2Response
        {
            Items = result.Data.Items.Select(item => new DashboardV2Dto
            {
                Id = item.Id, Name = item.Name, Icon = item.Icon, Type = item.Type.FromDashboardType(), Rows = item.Rows,
                Columns = item.Columns, PositionedWidgets = item.PositionedWidgets, CalculatedWidgets = item.CalculatedWidgets
            }).ToList(),
            Page = result.Data.Page, PageSize = result.Data.PageSize, TotalCount = result.Data.TotalCount,
            CanManage = result.Data.CanManage, IsOwner = result.Data.IsOwner
        });
    }
}

internal sealed class DisplayDashboardsV2Response
{
    public List<DashboardV2Dto> Items { get; init; } = [];
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public bool CanManage { get; init; }
    public bool IsOwner { get; init; }
}

internal sealed class DashboardV2Dto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Icon { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public int Rows { get; init; }
    public int Columns { get; init; }
    public JsonArray PositionedWidgets { get; init; } = [];
    public JsonArray CalculatedWidgets { get; init; } = [];
}
