using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Application.Features.GetUser;

internal sealed class GetUserHandler(IQueryUserRepository repository) : IQueryHandler<GetUserQuery, User>
{
    public async Task<Result<User>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUser(request.UserId, cancellationToken);

        if (user is null)
            return Result<User>.Failure(GetUserErrors.UserNotFound);
        
        return Result<User>.Success(user);
    }
}
