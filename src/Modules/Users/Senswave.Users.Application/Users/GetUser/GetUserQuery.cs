using Senswave.Abstractions.Queries;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Application.Users.GetUser;

public class GetUserQuery : IQuery<User>
{
    public Guid UserId { get; set; }
}
