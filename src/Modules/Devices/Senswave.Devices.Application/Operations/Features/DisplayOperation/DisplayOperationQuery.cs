using Senswave.Devices.Domain.Operations.Entities;

namespace Senswave.Devices.Application.Operations.Features.DisplayOperation;

public class DisplayOperationQuery : IQuery<ExtendedOperationModel>
{
    public Guid UserId { get; set; }

    public Guid OperationId { get; set; }
}