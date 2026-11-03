using Senswave.DataSources.Api.Brokers.Brokers.GetBrokers;
using Senswave.DataSources.Application.Brokers.Brokers.Features.GetBrokersV2;

namespace Senswave.DataSources.Api.Brokers.Brokers.GetBrokersV2;

internal sealed class GetBrokersV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("datasources/brokers", GetBrokers)
            .MapToApiVersion(2)
            .WithTags(DataSourcesModule.BrokersTag)
            .WithGroupName(DataSourcesModule.GroupName)
            .Produces<GetBrokersResponse>(200)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> GetBrokers(IMediator mediator, IRequestContext context, [FromQuery] int page = 1, [FromQuery] int size = 10)
    {
        var query = new GetBrokersV2Query
        {
            UserId = context.UserId,
            Page = page,
            Size = size
        };

        var result = await mediator.Send(query);

        if (result.IsFailure)
            return result.ToResultsDetails();

        var response = result.ToBrokersResponse();
        return Results.Ok(response);
    }
}
