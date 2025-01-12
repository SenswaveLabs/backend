using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.Shared.Extensions;
using Senswave.Users.Api.Features.GetUser;
using Senswave.Users.Api.Features.UpdateSettings;
using Senswave.Users.Application.Features.GetUser;

namespace Senswave.Users.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class UsersController(IMediator mediator, IRequestContext context)
{
    [HttpGet]
    [ProducesResponseType(typeof(GetUserResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(401)]
    public async Task<IResult> GetSettings()
    {
        var query = new GetUserQuery
        {
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var dto = result.Data.ToResponse();

        return Results.Ok(dto);
    }

    [HttpPatch("settings")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(401)]
    public async Task<IResult> UpdateSettings(UpdateSettingsRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        return Results.NoContent();
    }
}
