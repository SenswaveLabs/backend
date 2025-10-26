namespace Senswave.Users.Application.Auth.Google;

public interface IGoogleService
{
    Task<Result<ExternalUserDataModel>> RetriverExternalUserInfo(string idToken, CancellationToken cancellationToken = default);
}
