using MassTransit;
using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Services;
using Senswave.Integration.Homes.IsHomeOwner;

namespace Senswave.Automations.Application.Services;

public class AutomationAccessService(
    IRequestClient<IsHomeOwnerRequest> ishomeRequestClient) 
    : IAutomationAccessService
{
    public async Task<Result> IsOwner(Guid homeId, Guid userId, CancellationToken cancellationToken)
    {
        var ownership = await ishomeRequestClient.GetResponse<IsHomeOwnerResponse>(
            new IsHomeOwnerRequest
            {
                HomeId = homeId,
                UserId = userId
            });

        if (ownership.Message.IsSuccess)
            return Result.Success();

        return Result.Failure([]);
    }
}