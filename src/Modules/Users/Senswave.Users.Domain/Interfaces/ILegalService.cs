namespace Senswave.Users.Domain.Interfaces;
public interface ILegalService
{
    Task<bool> VerifyLegal(CancellationToken cancellationToken = default);
}
