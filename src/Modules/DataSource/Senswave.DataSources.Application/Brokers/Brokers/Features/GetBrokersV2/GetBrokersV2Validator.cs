using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Brokers.Features.GetBrokersV2;

public class GetBrokersV2Validator : AbstractValidator<GetBrokersV2Query>
{
    public GetBrokersV2Validator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
