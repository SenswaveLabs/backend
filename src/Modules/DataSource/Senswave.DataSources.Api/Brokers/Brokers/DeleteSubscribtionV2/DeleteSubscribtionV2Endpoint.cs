using Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteSubscribtionV2;

namespace Senswave.DataSources.Api.Brokers.Brokers.DeleteSubscribtionV2;

internal sealed class DeleteSubscribtionV2Endpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("datasources/brokers/{brokerId:guid}/subscriptions/{subscriptionId:guid}", DeleteV2)
            .MapToApiVersion(2)
            .WithTags(DataSourcesModule.BrokerSubscribtionsTag)
            .WithGroupName(DataSourcesModule.GroupName)
            .Produces(204)
            .Produces(401)
            .Produces<ErrorProblemDetails>(400)
            .Produces<ErrorProblemDetails>(404);
    }

    [Authorize(AuthenticationSchemes = "Identity.Bearer")]
    private async Task<IResult> DeleteV2(
        [FromRoute] Guid brokerId,
        [FromRoute] Guid subscriptionId,
        IMediator mediator,
        IRequestContext context)
    {
        var command = new DeleteSubscribtionV2Command
        {
            SubscriptionId = subscriptionId,
            BrokerId = brokerId,
            UserId = context.UserId
        };

        var result = await mediator.Send(command);

        if (result.IsFailure)
            return result.ToResultsDetails();

        return Results.NoContent();
    }
}
