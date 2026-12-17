namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteSubscribtionV2;

public class DeleteSubscribtionV2Validator : AbstractValidator<DeleteSubscribtionV2Command>
{
    public DeleteSubscribtionV2Validator()
    {
        RuleFor(x => x.SubscriptionId)
            .NotEmpty();

        RuleFor(x => x.BrokerId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
