using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.Automations.Api.Features.CreateAutomation;
using Senswave.Automations.Api.Features.DeleteAutomation;
using Senswave.Automations.Api.Features.DisplayAutomations;
using Senswave.Automations.Api.Features.EnableAutomation;
using Senswave.Automations.Api.Features.UpdateAutomation;
using Senswave.Automations.Application.Features.DisplayAutomation;
using Senswave.Automations.Application.Features.DisplayAutomations;
using Senswave.Automations.Application.Models;
using Senswave.Shared.Extensions;

namespace Senswave.Automations.Api.Controllers;


[ApiController]
[Route("api/automations")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class AutomationController(IMediator mediator, IRequestContext context)
{
    
    [HttpPost]
    [ProducesResponseType(typeof(AutomationCreatedResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> CreateAutomation([FromBody] CreateAutomationRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToAutomationCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpGet("display")]
    [ProducesResponseType(typeof(DisplayAutomationsResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayAutomations([FromQuery] Guid homeId)
    {
        var query = new DisplayAutomationsQuery
        {
            HomeId = homeId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data.ToResponse();

        return Results.Ok(response);
    }

    [HttpDelete("{automationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteAutomation(Guid automationId)
    {
        var command = automationId.ToDeleteCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
    
    [HttpGet("{automationId:guid}/display")]
    [ProducesResponseType(typeof(AutomationModel), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> DisplayAutomation([FromRoute] Guid automationId)
    {
        var query = new DisplayAutomationQuery
        {
            AutomationId = automationId,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        return Results.Ok(result.Data);
    }

    [HttpPatch("{automationId:guid}/enable")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> EnableAutomation([FromRoute] Guid automationId, [FromBody] EnableAutomationRequest request)
    {
        var command = request.ToCommand(context.UserId, automationId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
    
    [HttpPatch("{automationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> UpdateAutomation([FromRoute] Guid automationId, [FromBody] UpdateAutomationRequest request)
    {
        var command = request.ToCommand(context.UserId, automationId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
