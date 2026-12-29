using MediatR;

namespace Senswave.Infrastructure.Behaviors;

internal sealed class LoggingBehaviour<TRequest, TResponse>(ILogger<TRequest> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        logger.LogInformation("[Request: {Request}] Processing started.", typeof(TRequest).Name);

        var response = await next(cancellationToken);

        if (response.IsFailure)
        {
            var level = response.Errors.Any(x => x.Type == ErrorType.ServerFail) ? LogLevel.Error : LogLevel.Warning;

            logger.Log(level, "[Request: {Request}] [ErrorCodes: {ErrorCodes}] Processing failed.",
                typeof(TRequest).Name,
                string.Join(", ", response.Errors.Select(x => x.Code)));
            return response;
        }

        logger.LogInformation("[Request: {Request}] Processing succeeded.", typeof(TRequest).Name);
        return response;
    }
}
