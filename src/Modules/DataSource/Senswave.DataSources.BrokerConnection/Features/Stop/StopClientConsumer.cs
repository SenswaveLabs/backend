using MassTransit;
using Senswave.Shared.Resulting;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Stop;
using Senswave.Integration.Shared;


namespace Senswave.DataSources.BrokerConnection.Features.Stop;

public class StopClientConsumer(IClientService clientService) : IConsumer<StopClientRequest>
{
    #region Error

    private static Error FailedToStart = Error.Failure("FailedToStart");

    #endregion

    public async Task Consume(ConsumeContext<StopClientRequest> context)
    {
        var model = context.Message;

        var result = clientService.StopConnection(context.Message.BrokerId);

        var response = result.IsSuccess ? Success() : Failure(result.Errors);

        await context.RespondAsync(response);
    }

    #region Messages

    public static StopClientResponse Failure(IError[] errors) => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = errors.Length > 0 ? (Error)errors[0] : FailedToStart,
    };


    public static StopClientResponse Success() => new()
    {
        StatusCode = InternalRequestStatus.Success
    };

    #endregion
}
