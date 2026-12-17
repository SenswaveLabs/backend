namespace Senswave.DataSources.Application.Brokers.Brokers.Features.DeleteBrokerV2;

public class DeleteBrokerV2Validator : AbstractValidator<DeleteBrokerV2Command>
{
    public DeleteBrokerV2Validator()
    {
        RuleFor(x => x.BrokerId)
            .NotEmpty();

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
