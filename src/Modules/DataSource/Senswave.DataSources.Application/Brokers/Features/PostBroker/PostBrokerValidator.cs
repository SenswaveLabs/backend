using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Features.PostBroker;

public class PostBrokerConnectionValidator : AbstractValidator<CreateBrokerConnectionCommand>
{
    public PostBrokerConnectionValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(3, 30);

        RuleFor(x => x.Description)
            .Length(0, 300);

        RuleFor(x => x.Url)
            .NotEmpty()
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute))
            .MaximumLength(300);

        RuleFor(x => x.ClientName)
            .NotEmpty()
            .Length(3, 30);

        RuleFor(x => x.Port)
            .GreaterThan(0);

        RuleFor(x => x.Protocol)
            .NotEmpty()
            .Length(1, 10);

        RuleFor(x => x.Username)
            .NotEmpty()
            .Length(3, 30);

        RuleFor(x => x.Password)
            .NotEmpty()
            .Length(3, 30);
    }
}
