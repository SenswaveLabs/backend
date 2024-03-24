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
        logger.LogInformation("Request path: {@RequestPath}. Request Id: {RequestId}. Processing started.");

        var response = await next();

        if (response.IsFailure)
        {
            logger.LogError("Request path: {@RequestPath}. Request Id: {RequestId}. Finished processing with errors {@Errors}.", response.Errors);
            return response;
        }

        logger.LogInformation("Request path: {@RequestPath}. Request Id: {RequestId}. Finished processing with success.");
        return response;
    }
}
