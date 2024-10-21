using MassTransit;
using Senswave.Integration.User;
using Senswave.Users.Domain.Repositories;

namespace Senswave.Users.Infrastructure.Consumers;

public class UserByEmailConsumer(IQueryUserRepository queryUserRepository): IConsumer<UserByEmailRequest>
{
    public async Task Consume(ConsumeContext<UserByEmailRequest> context)
    {
        var user = await queryUserRepository.GetUserByEmail(context.Message.Email, context.CancellationToken);

        Guid? response = null;

        if (user != null)
            response = user.Id;
        
        await context.RespondAsync<UserByEmailResponse>(new UserByEmailResponse
        {
            UserId = response
        });
    }
}