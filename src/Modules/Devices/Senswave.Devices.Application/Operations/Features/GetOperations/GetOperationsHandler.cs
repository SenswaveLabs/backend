using Senswave.Devices.Domain.Devices.Repositories;
using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Application.Operations.Features.GetOperations;

public class GetOperationsHandler(IConsumersOperationRepository repository)
    : IQueryHandler<GetOperationsQuery, IEnumerable<Operation>>
{
    public async Task<IResult<IEnumerable<Operation>>> Handle(GetOperationsQuery request, CancellationToken cancellationToken)
    {
        var operations = await repository.GetOperationsToHome(request.UserId, request.HomeId, request.Page, request.Size, cancellationToken);

        if (operations.Count == 0)
        {
            return Result<IEnumerable<Operation>>.Failure([GetOperationsErrors.OperationsNotFound]);
        }

        return Result<IEnumerable<Operation>>.Success(operations);
    }
}