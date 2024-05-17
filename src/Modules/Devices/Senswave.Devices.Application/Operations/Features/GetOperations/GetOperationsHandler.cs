using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Application.Operations.Features.GetOperations;

public class GetOperationsHandler(IOperationQueryRepository repository)
    : IQueryHandler<GetOperationsQuery, IEnumerable<Operation>>
{
    public async Task<IResult<IEnumerable<Operation>>> Handle(GetOperationsQuery request, CancellationToken cancellationToken)
    {
        var operations = await repository.GetOperations(request.UserId, request.DeviceId, request.Page, request.Size, cancellationToken);

        if (operations.Count == 0)
        {
            return Result<IEnumerable<Operation>>.Failure([GetOperationsErrors.OperationsNotFound]);
        }

        return Result<IEnumerable<Operation>>.Success(operations);
    }
}