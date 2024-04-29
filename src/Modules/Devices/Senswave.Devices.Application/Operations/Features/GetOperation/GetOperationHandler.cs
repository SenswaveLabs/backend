using Senswave.Devices.Domain.Operations.Entities;
using Senswave.Devices.Domain.Operations.Repositories;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class GetOperationHandler(IConsumersOperationRepository repository):
    IQueryHandler<GetOperationQuery, Operation>
{
    public async Task<IResult<Operation>> Handle(GetOperationQuery request, CancellationToken cancellationToken)
    {
        var operation = await repository.GetOperation(request.UserId, request.OperationId, cancellationToken);

        if (operation == null)
        {
            return Result<Operation>.Failure([GetOperationError.OperationNotFound]);
        }

        return Result<Operation>.Success(operation);
    }
}