using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.DataSources.BrokerConnection.Services;
using Senswave.Integration.DataSource.BrokerConnection.Start;
using Senswave.Integration.Shared;
using Senswave.Shared.Resulting;

namespace Senswave.DataSources.BrokerConnection.Features.Start;

public class StartClientConsumer(IClientService clientService) : IConsumer<StartClientRequest>
{
    #region Error

    private static Error FailedToStart = Error.Failure("FailedToStart");

    #endregion

    public async Task Consume(ConsumeContext<StartClientRequest> context)
    {
        var model = context.Message.ToModel();

        var result = await clientService.StartConnection(model, context.CancellationToken);

        var response = result.IsSuccess ? Success() : Failure(result.Errors);
        
        await context.RespondAsync(response);
    }

    #region Messages

    public static StartClientResponse Failure(IError[] errors) => new()
    {
        StatusCode = InternalRequestStatus.Failure,
        Error = errors.Length > 0 ? (Error) errors[0] : FailedToStart,
    };


    public static StartClientResponse Success() => new()
    {
        StatusCode = InternalRequestStatus.Success
    };

    #endregion
}
