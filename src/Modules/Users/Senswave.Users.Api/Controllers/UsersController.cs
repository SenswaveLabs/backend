using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.Users.Api.Features.GetSettings;
using Senswave.Users.Application.Features.GetSettings;
using Senswave.Shared.Extensions;
using Senswave.Users.Api.Extensions;
using Senswave.Users.Application.Features.PatchSettings;
using Senswave.Users.Api.Features.PatchSettings;

namespace Senswave.Users.Api.Controllers;

[ApiController]
[Route("api/user")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class UsersController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(GetUserDto), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(401)]
    public async Task<IResult> GetSettings()
    {
        var query = new GetUserQuery
        {
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        var dto = result.Data.ToDto();

        return Results.Ok(dto);
    }

    [HttpPatch("settings")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(401)]
    public async Task<IResult> PatchSettings(PatchSettingsDto dto)
    {
        var command = dto.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
        {
            return result.ToResultsDetails();
        }

        return Results.NoContent();
    }
}
