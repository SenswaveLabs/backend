namespace Senswave.Users.Domain.Interfaces;

public interface IUserActivityService
{
    /// <summary>
    /// Saves that the user is active now, at most once per tracking interval. Never fails the
    /// caller: a failed save is only logged.
    /// </summary>
    Task Track(Guid userId, CancellationToken cancellationToken);
}
