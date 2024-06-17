using FluentValidation;
using MediatR;
using Senswave.Abstractions.Resulting;
using Senswave.Shared.Resulting;

namespace Senswave.Infrastructure.Behaviors;

internal sealed class ValidationBehaviour<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators, 
    ILogger<IPipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : class, IResult
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            logger.LogInformation("Request: {@RequestPath}. Request Id: {RequestId}. Validation skip.");
            return await next();
        }

        logger.LogDebug("Request: {@RequestPath}. Request Id: {RequestId}. Validation start.");

        var errors = validators.Select(validator => validator.Validate(request))
            .SelectMany(validationResult => validationResult.Errors)
            .Where(validationFailure => validationFailure is not null)
            .Select(error => Error.Validation(error.ErrorCode, description: error.ErrorMessage))
            .Distinct()
            .ToArray();

        if (errors.Length != 0)
        {
            logger.LogError("Request: {@RequestPath}. Request Id: {RequestId}. Validation failed: {@errors}.", errors);

            if (typeof(TResponse) == typeof(Result) || typeof(TResponse) == typeof(IResult))
                return (Result.Failure(errors) as TResponse)!;

            var result = typeof(Result<>)!
                .GetGenericTypeDefinition()!
                .MakeGenericType(typeof(TResponse).GenericTypeArguments[0])!
                .GetMethod(nameof(Result.Failure))!
                .Invoke(null, [errors])!;

            return (TResponse)result;
        }

        logger.LogInformation("Request: {@RequestPath}. Request Id: {RequestId}. Validation success.");
        return await next();
    }
}
