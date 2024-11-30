using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.Automations.Api.Extensions;
using Senswave.Automations.Api.Features.PostAutomation;
using Senswave.Shared.Extensions;

namespace Senswave.Automations.Api.Controllers;


[ApiController]
[Route("api/automations")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class AutomationController(IMediator mediator, IRequestContext context)
{
    
    [HttpPost]
    [ProducesResponseType(typeof(AutomationCreatedDto), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> PostAutomation([FromBody] PostAutomationDto automationDto)
    {
        var command = automationDto.ToCommand(context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new AutomationCreatedDto
        {
            Id = result.Data
        };

        return Results.Created($"/{result.Data}", response);
    }
}
