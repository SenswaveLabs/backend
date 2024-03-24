using MediatR;
using Senswave.Abstractions.Queries;
using Senswave.Abstractions.Resulting;

namespace Senswave.Abstractions.Handlers;

public interface IResultHandler<TRequest, TResponse> : IRequestHandler<TRequest, IResult<TResponse>>
    where TRequest : IQuery<TResponse>;
