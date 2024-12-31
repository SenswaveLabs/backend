using Senswave.Homes.Api.Homes.Features.CreateHome;
using Senswave.Homes.Api.Homes.Features.DeleteHome;
using Senswave.Homes.Api.Homes.Features.DeleteHomeDataSource;
using Senswave.Homes.Api.Homes.Features.GetCurrentHome;
using Senswave.Homes.Api.Homes.Features.GetHome;
using Senswave.Homes.Api.Homes.Features.GetHomes;
using Senswave.Homes.Api.Homes.Features.SetHomeDataSource;
using Senswave.Homes.Api.Homes.Features.UpdateHome;
using Senswave.Homes.Application.Homes.Features.DeleteHomeDataSource;
using Senswave.Homes.Application.Homes.Features.Display;
using Senswave.Homes.Application.Homes.Features.GetCurrentHome;
using Senswave.Homes.Application.Homes.Features.GetHome;
using Senswave.Homes.Application.Homes.Features.GetHomes;
using Senswave.Homes.Application.Homes.Models;

namespace Senswave.Homes.Api.Homes;

[ApiController]
[Route("api/homes")]
[Authorize(AuthenticationSchemes = "Identity.Bearer")]
public class HomeController(IMediator mediator, IRequestContext context)
{

    [HttpGet("homes")]
    [ProducesResponseType(typeof(GetHomesResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetHomes([FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var query = new GetHomesQuery
        {
            Page = page,
            Size = size,
            UserId = context.UserId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var data = result.ToResponse(context.UserId);

        return Results.Ok(data);
    }

    [HttpGet("homes/current")]
    [ProducesResponseType(typeof(CurrentHomeResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetCurrentHome(
        [FromQuery] double? latitude = null,
        [FromQuery] double? longitude = null)
    {
        var query = new GetCurrentHomeQuery
        {
            UserId = context.UserId,
            Latitude = latitude,
            Longitude = longitude
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = GetCurrentHomeExtensions.ToResponse(result.Data);

        return Results.Ok(response);
    }

    [HttpGet("homes/{homeId:guid}")]
    [ProducesResponseType(typeof(GetHomeResponse), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> GetHome([FromRoute] Guid homeId)
    {
        var query = new GetHomeQuery
        {
            UserId = context.UserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();

        return Results.Ok(response);
    }

    [HttpGet("homes/{homeId:guid}/display")]
    [ProducesResponseType(typeof(DisplayHomeModel), 200)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<IResult> Display([FromRoute] Guid homeId)
    {
        var query = new DisplayHomeQuery
        {
            UserId = context.UserId,
            HomeId = homeId
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.Data;

        return Results.Ok(response);
    }

    [HttpPost("homes")]
    [ProducesResponseType(201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<IResult> CreateHome([FromBody] CreateHomeRequest request)
    {
        var command = request.ToCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        var response = result.ToCreatedResponse();

        return Results.Created($"/{result.Data.Id}", response);
    }

    [HttpDelete("homes/{homeId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteHome([FromRoute] Guid homeId)
    {
        var command = homeId.ToDeleteHomeCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpPatch("homes/{homeId:guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> UpdateHome([FromRoute] Guid homeId, [FromBody] UpdateHomeRequest request)
    {
        var command = request.ToCommand(context.UserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        return Results.NoContent();
    }

    [HttpPut("homes/{homeId:guid}/datasource")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> AssignHomeDataSource([FromRoute] Guid homeId, [FromBody] AssignHomeDataSourceRequest request)
    {
        var command = request.ToCommand(context.UserId, homeId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }

    [HttpDelete("homes/{homeId:guid}/datasource")]
    [ProducesResponseType(204)]
    [ProducesResponseType(401)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<IResult> DeleteHomeDataSource([FromRoute] Guid homeId)
    {
        var command = homeId.ToDeleteHomeDataSourceCommand(context.UserId);

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();
        
        return Results.NoContent();
    }
}