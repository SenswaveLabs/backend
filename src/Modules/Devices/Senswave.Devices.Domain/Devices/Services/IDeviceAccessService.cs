using Senswave.Devices.Domain.Devices.Models;

namespace Senswave.Devices.Domain.Devices.Services;

public interface IDeviceAccessService
{
    Task<Result> IsOwner(Guid userId, Guid deviceId, CancellationToken cancellationToken);
    Task<Result> IsOwner(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken);
    Task<Result> CanManageHome(Guid userId, Guid homeId, CancellationToken cancellationToken);
    Task<Result> CanManageHome(Guid userId, Guid homeId, Error notFound, CancellationToken cancellationToken);
    Task<Result> CanDisplayHome(Guid userId, Guid homeId, CancellationToken cancellationToken);
    Task<Result> CanDisplay(Guid userId, Guid deviceId, CancellationToken cancellationToken);
    Task<Result> CanDisplay(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken);
    Task<Result> CanAct(Guid userId, Guid deviceId, CancellationToken cancellationToken);
    Task<Result> CanAct(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken);
    Task<Result> CanManage(Guid userId, Guid deviceId, CancellationToken cancellationToken);
    Task<Result> CanManage(Guid userId, Guid deviceId, Error notFound, CancellationToken cancellationToken);

    /// <summary>Resolves the user's access level to a single device. Returns <see cref="AccessLevel.None"/> when the user has no access.</summary>
    Task<AccessLevel> GetAccessLevel(Guid userId, Guid deviceId, CancellationToken cancellationToken);

    /// <summary>Resolves the user's access level to a home. Returns <see cref="AccessLevel.None"/> when the user has no access.</summary>
    Task<AccessLevel> GetHomeAccessLevel(Guid userId, Guid homeId, CancellationToken cancellationToken);

    /// <summary>
    /// Resolves the user's access level to many devices at once (one sharing query for the whole batch).
    /// The caller provides each device's home owner and the user's access to that home.
    /// </summary>
    Task<IReadOnlyDictionary<Guid, AccessLevel>> GetAccessLevels(Guid userId, IReadOnlyCollection<DeviceAccessScope> devices, CancellationToken cancellationToken);
}
