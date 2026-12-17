using Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBrokerV2;

namespace Senswave.DataSources.Api.Brokers.Brokers.DeleteBrokerV2;

internal sealed class DeleteBrokerV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("datasources/brokers/{brokerId:guid}", DeleteV2)
            .MapToApiVersion(2)
            .WithTags(DataSourcesModule.BrokersTag)
            .WithGroupName(DataSourcesModule.GroupName)
            .Produces(204)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DeleteV2([FromRoute] Guid brokerId, IMediator mediator, IRequestContext context)
    {
        var command = new DeleteBrokerV2Command
        {
            BrokerId = brokerId,
            UserId = context.UserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
