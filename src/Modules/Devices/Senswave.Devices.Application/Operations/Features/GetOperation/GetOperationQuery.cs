using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Application.Operations.Features.GetOperation;

public class GetOperationQuery: IQuery<ExtendedOperationDto>
{
    public Guid UserId { get; set; }
    
    public Guid OperationId { get; set; }
}