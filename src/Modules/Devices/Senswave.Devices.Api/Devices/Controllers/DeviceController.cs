using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.Devices.Api.Devices.Contracts.GetDevices;
using Senswave.Devices.Api.Devices.Extensions;
using Senswave.Devices.Application.Devices.Features.GetDevices;
using Senswave.Shared.Extensions;

namespace Senswave.Devices.Api.Devices.Controllers;

[ApiController]
[Route("api/devices")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class DeviceController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DeviceDTO>), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetUserBrokers([FromQuery] Guid homeId, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var query = new GetDevicesQuery
        {
            UserId = context.SessionUserId,
            HomeId = homeId,
            Page = page,
            Size = size,
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.Data
            .Select(x => x.ToListItemDto());

        return Results.Ok(data);
    }
}
