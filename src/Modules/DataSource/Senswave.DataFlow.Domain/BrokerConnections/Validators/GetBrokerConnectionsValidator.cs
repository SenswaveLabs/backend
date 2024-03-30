using FluentValidation;
using Senswave.DataSource.Domain.Connections.Queries;

namespace Senswave.DataSource.Domain.Connections.Validators;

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
