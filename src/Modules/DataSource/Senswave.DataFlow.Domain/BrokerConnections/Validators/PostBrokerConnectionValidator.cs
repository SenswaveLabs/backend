using FluentValidation;
using Senswave.DataSources.Domain.BrokerConnections.Commands;

namespace Senswave.DataSources.Domain.BrokerConnections.Validators;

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
            .Must(IsValidUrl)
            .MaximumLength(300);

        RuleFor(x => x.ClientName)
            .NotEmpty()
            .Length(3, 30);

        RuleFor(x => x.Port)
            .GreaterThan((short)0);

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

    private bool IsValidUrl(string url)
    {
        return Uri.IsWellFormedUriString(url, UriKind.RelativeOrAbsolute);
    }
}
