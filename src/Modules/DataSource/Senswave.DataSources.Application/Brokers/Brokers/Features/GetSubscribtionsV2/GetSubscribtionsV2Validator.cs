using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetSubscribtionsV2;

public class GetSubscribtionsV2Validator : AbstractValidator<GetSubscribtionsV2Query>
{
    public GetSubscribtionsV2Validator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.BrokerId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .GreaterThanOrEqualTo(1);
    }
}
