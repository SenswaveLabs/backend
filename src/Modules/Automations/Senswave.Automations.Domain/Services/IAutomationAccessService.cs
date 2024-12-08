using Senswave.Abstractions.Resulting;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationAccessService
{
    public Task<Result> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken);
    public Task<Result> CanDisplay(Guid homeId, Guid userId, CancellationToken cancellationToken);

    public Task<Result> CanManage(Guid homeId, Guid userId, CancellationToken cancellationToken);

    public Task<Result> CanActDevices(IList<Guid> operationIds, Guid userId, CancellationToken cancellationToken);

}