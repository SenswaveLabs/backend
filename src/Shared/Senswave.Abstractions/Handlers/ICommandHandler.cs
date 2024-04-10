using MediatR;
using Senswave.Abstractions.Commands;
using Senswave.Abstractions.Resulting;

namespace Senswave.Abstractions.Handlers;

public interface ICommandHandler<TRequest, TResponse> : IRequestHandler<TRequest, IResult<TResponse>>
    where TRequest : ICommand<TResponse>;

public interface ICommandHandler<TRequest> : IRequestHandler<TRequest, IResult>
    where TRequest : ICommand;