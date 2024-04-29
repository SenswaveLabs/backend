using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Dashboards.Contracts.GetWidget;
using Senswave.Devices.Api.Dashboards.Extensions;
using Senswave.Devices.Application.Dashboards.Features.GetWidget;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Dashboards.Controllers;

[ApiController]
[Route("api/devices/widgets")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class WidgetController(IMediator mediator, IRequestContext context)
{

    [HttpGet("{widgetId}")]
    [ProducesResponseType(typeof(WidgetResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetWidget([FromRoute] Guid widgetId)
    {
        var query = new GetWidgetQuery
        {
            UserId = context.SessionUserId,
            WidgetId = widgetId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var response = result.Data.ToResponse();

        return Results.Ok(response);
    }
}