using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Senswave.Abstractions.Contexts;
using Senswave.Automations.Api.Extensions;
using Senswave.Automations.Api.Features.EnableAutomation;
using Senswave.Automations.Api.Features.GetAutomations;
using Senswave.Automations.Api.Features.PatchAutomation;
using Senswave.Automations.Api.Features.PostAutomation;
using Senswave.Automations.Application.Features.AutomationDto;
using Senswave.Automations.Application.Features.DeleteAutomation;
using Senswave.Automations.Application.Features.EnableAutomation;
using Senswave.Automations.Application.Features.GetAutomation;
using Senswave.Automations.Application.Features.GetAutomations;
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

    [HttpGet("{homeId:guid}")]
    [ProducesResponseType(typeof(GetAutomationsDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetAutomations([FromRoute] Guid homeId)
    {
        var query = new GetAutomationsQuery
        {
            HomeId = homeId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = new GetAutomationsDto
        {
            Items = result.Data
        };
        
        return Results.Ok(response);
    }

    [HttpDelete("{automationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteAutomation(Guid automationId)
    {
        var command = new DeleteAutomationCommand
        {
            AutomationId = automationId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
    
    [HttpGet("single/{automationId:guid}")]
    [ProducesResponseType(typeof(AutomationDto), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetAutomation([FromRoute] Guid automationId)
    {
        var query = new GetAutomationQuery
        {
            AutomationId = automationId,
            UserId = context.SessionUserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        return Results.Ok(result.Data);
    }

    [HttpPatch("enable/{automationId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> EnableAutomation([FromRoute] Guid automationId, [FromBody] EnableDto enableDto)
    {
        var command = new EnableAutomationCommand
        {
            AutomationId = automationId,
            UserId = context.SessionUserId,
            IsEnabled = enableDto.IsEnabled
        };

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
    public async Task<IResult> PatchAutomation([FromRoute] Guid automationId, [FromBody] PatchAutomationDto automationDto)
    {
        var command = automationDto.ToPatchCommand(automationId, context.SessionUserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
