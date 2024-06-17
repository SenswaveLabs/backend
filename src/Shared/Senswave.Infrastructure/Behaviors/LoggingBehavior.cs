using MediatR;
using Senswave.Abstractions.Resulting;

namespace Senswave.Infrastructure.Behaviors;

internal sealed class LoggingBehaviour<TRequest, TResponse>(ILogger<IPipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        logger.LogInformation("Request: {@RequestPath}. Request Id: {RequestId}. Processing started.");

        var response = await next();

        if (response.IsFailure)
        {
            logger.LogError("Request: {@RequestPath}. Request Id: {RequestId}. Procesing failed: {@Errors}.", response.Errors);
            return response;
        }

        logger.LogInformation("Request: {@RequestPath}. Request Id: {RequestId}. Processing succeded.");
        return response;
    }
}
