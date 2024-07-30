using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.PublishMessage;
using Senswave.Integration.Shared;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.BrokerConnection.Features.PublishMessage;

public class PublishMessageConsumer(IClientService clientService) : IConsumer<PublishMessageRequest>
{
    public async Task Consume(ConsumeContext<PublishMessageRequest> context)
    {
        var result = await clientService.PublishToClient(context.Message.BrokerId, context.Message.Topic, context.Message.Payload, context.CancellationToken);

        var status = result.IsSuccess ? Success() : Failure(result.Errors);

        await context.RespondAsync(status);
    }

    #region Messages

    public static PublishMessageResponse Failure(IError[] errors) => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = errors.Length > 0 ? (Error)errors[0] : Error.None
    };


    public static PublishMessageResponse Success() => new()
    {
        StatusCode = InternalRequestStatus.Success
    };

    #endregion
}
