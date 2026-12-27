using Senswave.Automations.Domain.Entities;

namespace Senswave.Automations.Domain.Services;

public interface IAutomationAccessService
{
    bool IsOwner(HomeReference homeReference, Guid userId);
    Task<Result> CanDisplayHome(HomeReference homeReference, Guid userId, CancellationToken cancellationToken);

    Task<Result> CanDisplayHome(Guid homeId, Guid userId, Error notFound, CancellationToken cancellationToken);

    Task<Result> CanManageHome(HomeReference homeReference, Guid userId, CancellationToken cancellationToken);

    Task<Result> CanManageHome(HomeReference homeReference, Guid userId, Error notFound, CancellationToken cancellationToken);

    Task<Result> CanActDevices(Guid homeId, IList<Guid> operationIds, Guid userId, CancellationToken cancellationToken);

}
