using Senswave.Abstractions.Queries;
using Senswave.Users.Domain.Entity;

namespace Senswave.Users.Application.Features.GetSettings;

public class GetUserQuery : IQuery<User>
{
    public Guid UserId { get; set; }
}
