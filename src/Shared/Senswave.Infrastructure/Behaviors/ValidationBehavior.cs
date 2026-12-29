using FluentValidation;
using MediatR;
using Senswave.Infrastructure.Diagnostics;

namespace Senswave.Infrastructure.Behaviors;

internal sealed class ValidationBehaviour<TRequest, TResponse>(
    IInfrastructureDiagnosticsActivityProvider activityProvider,
    IEnumerable<IValidator<TRequest>> validators,
    ILogger<TRequest> logger) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : Result
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            logger.LogDebug("[Request: {Request}] Validation skipped.", typeof(TRequest).Name);
            return await next(cancellationToken);
        }

        using (var activity = activityProvider.StartActivity("infrastructure.validation"))
        {
            activity?.AddTag("infrastructure.validation.length", validators.Count());

            var failures = validators.Select(validator => validator.Validate(request))
                .SelectMany(validationResult => validationResult.Errors)
                .Where(validationFailure => validationFailure is not null)
                .ToArray();

            var errors = failures
                .Select(error => Error.Validation(error.ErrorCode, description: error.ErrorMessage))
                .Distinct()
                .ToArray();

            if (errors.Length != 0)
            {
                logger.LogWarning("[Request: {Request}] [ErrorCodes: {ErrorCodes}] Validation failed.",
                    typeof(TRequest).Name,
                    string.Join(", ", failures.Select(x => $"{x.PropertyName}: {x.ErrorCode}").Distinct()));

                if (typeof(TResponse) == typeof(Result) || typeof(TResponse) == typeof(Result))
                    return (Result.Failure(errors) as TResponse)!;

                var methods = typeof(Result<>)!
                    .GetGenericTypeDefinition()!
                    .MakeGenericType(typeof(TResponse)
                    .GenericTypeArguments[0])!
                    .GetMethods();

                var method = methods.FirstOrDefault(
                    m => m.Name == nameof(Result.Failure) &&
                    m.GetParameters().Length == 1 &&
                    m.GetParameters()[0].ParameterType == typeof(Error[]))!;

                var result = method.Invoke(null, [errors])!;

                activity?.AddEvent(new("Validation failed."));

                return (TResponse)result;
            }

            activity?.AddEvent(new("Validated."));
            logger.LogDebug("[Request: {Request}] Validation succeeded.", typeof(TRequest).Name);
        }

        return await next(cancellationToken);
    }
}
