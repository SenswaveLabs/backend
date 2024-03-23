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
            logger.LogWarning("Request Type: {@RequestName}, Time: {@DateTimeUtc}, Validation skipped.",
                typeof(TRequest).Name,
                DateTime.UtcNow);
            return await next();
        }

        logger.LogInformation("Request Type: {@RequestName}, Time: {@DateTimeUtc}, Starting validation.",
            typeof(TRequest).Name,
            DateTime.UtcNow);

        var errors = validators.Select(validator => validator.Validate(request))
            .SelectMany(validationResult => validationResult.Errors)
            .Where(validationFailure => validationFailure is not null)
            .Select(error => error.ErrorMessage)
            .Distinct()
            .ToArray();

        if (errors.Length != 0)
        {
            logger.LogError("Request Type: {@RequestName}, Time: {@DateTimeUtc}, Validation failed.",
                typeof(TRequest).Name,
                DateTime.UtcNow);

            if (typeof(TResponse) == typeof(Result))
                return (ValidationResult.Failure(errors) as TResponse)!;
            
            object validationResult = typeof(Result<>)!
                .GetGenericTypeDefinition()!
                .MakeGenericType(typeof(TResponse).GenericTypeArguments[0])!
                .GetMethod(nameof(ValidationResult.Failure))!
                .Invoke(null, errors)!;

            return (TResponse)validationResult;
        }

        logger.LogInformation("Request Type: {@RequestName}, Time: {@DateTimeUtc}, Validation successfull.",
            typeof(TRequest).Name,
            DateTime.UtcNow);

        return await next();
    }
}
