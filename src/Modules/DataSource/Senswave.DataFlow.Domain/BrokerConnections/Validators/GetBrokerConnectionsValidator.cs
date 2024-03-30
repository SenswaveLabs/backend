using FluentValidation;
using Senswave.DataSources.Domain.BrokerConnections.Queries;

namespace Senswave.DataSources.Domain.BrokerConnections.Validators;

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
