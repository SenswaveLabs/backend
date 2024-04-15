using FluentValidation;

namespace Senswave.DataSources.Application.Brokers.Features.PatchBroker;

public class PatchBrokerValidator : AbstractValidator<PatchBrokerCommand>
{
    public PatchBrokerValidator()
    {
        RuleFor(x => x.Name)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Name))
            .Length(3, 30)
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Description)
            .Length(0, 300);

        RuleFor(x => x.Url)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Url))
            .Must(x => Uri.IsWellFormedUriString(x, UriKind.RelativeOrAbsolute))
            .When(x => !string.IsNullOrWhiteSpace(x.Url))
            .MaximumLength(300)
            .When(x => !string.IsNullOrWhiteSpace(x.Url));

        RuleFor(x => x.ClientName)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.ClientName))
            .Length(3, 30)
            .When(x => !string.IsNullOrWhiteSpace(x.ClientName));

        RuleFor(x => x.Port)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Protocol)
            .Empty()
            .When(x => string.IsNullOrWhiteSpace(x.Protocol))
            .Length(1, 10)
            .When(x => !string.IsNullOrWhiteSpace(x.Protocol));
    }
}
