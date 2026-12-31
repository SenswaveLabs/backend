using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Application.Operations.Features.GetOperationV2;

public class GetOperationV2Query : IQuery<Operation>
{
    public Guid UserId { get; set; }

    public Guid OperationId { get; set; }
}
