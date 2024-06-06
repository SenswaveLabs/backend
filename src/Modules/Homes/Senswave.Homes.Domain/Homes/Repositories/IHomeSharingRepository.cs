namespace Senswave.Homes.Domain.Homes.Repositories;

public interface IHomeSharingRepository
{
    Task<bool> UserCanReadHome(Guid userId, Guid homeId);
    Task<bool> HomeHasBroker(Guid homeId);
}
