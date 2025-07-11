using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Application.Features.GetUser;

internal sealed class GetUserHandler(
    IQueryUserRepository repository,
    ILogger<GetUserHandler> logger) : IQueryHandler<GetUserQuery, User>
{
    public async Task<Result<User>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUser(request.UserId, cancellationToken);

        if (user is null)
        {
            logger.LogError("[User: {userId}] User not found", request.UserId);
            return Result<User>.Failure(GetUserErrors.UserNotFound);
        }
        
        logger.LogInformation("[User: {userId}] User retrieved successfully", request.UserId);
        return Result<User>.Success(user);
    }
}
