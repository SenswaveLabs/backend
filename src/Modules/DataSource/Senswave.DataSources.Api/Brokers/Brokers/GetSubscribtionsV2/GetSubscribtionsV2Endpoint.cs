
using Senswave.DataSources.Api.Brokers.Brokers.GetSubscribtions;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetSubscribtionsV2;

namespace Senswave.DataSources.Api.Brokers.Brokers.GetSubscribtionsV2;

internal sealed class GetSubscribtionsV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("datasources/brokers/{brokerId:guid}/subscriptions", GetSubscribtionsV2)
            .MapToApiVersion(2)
            .WithTags(DataSourcesModule.BrokerSubscribtionsTag)
            .WithGroupName(DataSourcesModule.GroupName)
            .Produces<GetSubscribtionsResponse>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetSubscribtionsV2(
        [FromRoute] Guid brokerId,
        IMediator mediator,
        IRequestContext context,
        [FromQuery] int page = 1,
        [FromQuery] int size = 10)
    {
        var query = new GetSubscribtionsV2Query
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
