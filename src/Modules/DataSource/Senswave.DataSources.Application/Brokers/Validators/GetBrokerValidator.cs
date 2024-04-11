using FluentValidation;
using Senswave.DataSources.Application.Brokers.Queries;

namespace Senswave.DataSources.Application.Brokers.Validators;

public class GetBrokerConnectionsValidator : AbstractValidator<GetBrokerConnectionsQuery>
{
    public GetBrokerConnectionsValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.UserId)
            .NotEmpty();
    }
}
