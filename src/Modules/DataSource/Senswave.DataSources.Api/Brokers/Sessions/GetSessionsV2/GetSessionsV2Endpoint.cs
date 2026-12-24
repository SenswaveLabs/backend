using Senswave.DataSources.Api.Brokers.Sessions.GetSessions;
using Senswave.DataSources.Application.Brokers.Sessions.GetSessionsV2;

namespace Senswave.DataSources.Api.Brokers.Sessions.GetSessionsV2;

internal sealed class GetSessionsV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("datasources/brokers/{brokerId:guid}/sessions", GetSessionsV2)
            .MapToApiVersion(2)
            .WithTags(DataSourcesModule.BrokerSessionsTag)
            .WithGroupName(DataSourcesModule.GroupName)
            .Produces<GetSessionsResponse>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetSessionsV2(
        [FromRoute] Guid brokerId,
        IMediator mediator,
        IRequestContext context,
        [FromQuery] int page = 1,
        [FromQuery] int size = 5)
    {
        var query = new GetSessionsV2Query
        {
            UserId = context.UserId,
            BrokerId = brokerId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToResponse();
        return Results.Ok(response);
    }
}
