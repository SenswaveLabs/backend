using MediatR;
using Senswave.Abstractions.Resulting;

namespace Senswave.Abstractions.Commands;
public interface ICommand : IRequest<IResult>
{
}

public interface ICommand<TRequest> : IRequest<IResult<TRequest>>
{
}
