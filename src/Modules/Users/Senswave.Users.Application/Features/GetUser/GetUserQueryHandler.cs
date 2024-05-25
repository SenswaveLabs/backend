using Senswave.Users.Domain.Entity;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Application.Features.GetSettings;

internal sealed class GetUserQueryHandler(IQueryUserRepository repository) : IQueryHandler<GetUserQuery, User>
{
    public async Task<IResult<User>> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUser(request.UserId, cancellationToken);

        if (user is null)
        {
            return Result<User>.Failure([]);
        }

        return Result<User>.Success(user);
    }
}
