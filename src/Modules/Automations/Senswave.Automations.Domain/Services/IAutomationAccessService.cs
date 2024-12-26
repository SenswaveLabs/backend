using Senswave.Abstractions.Resulting;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationAccessService
{
    public Task<Result> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken);
    public Task<Result> CanDisplayHome(Guid homeId, Guid userId, CancellationToken cancellationToken);

    public Task<Result> CanManageHome(Guid homeId, Guid userId, CancellationToken cancellationToken);

    public Task<Result> CanActDevices(IList<Guid> operationIds, Guid userId, CancellationToken cancellationToken);

}