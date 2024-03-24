using FluentValidation;

namespace Senswave.Api.Feature.Ping.GetPing;

public class GetPingValidator : AbstractValidator<GetPingQuery>
{
    public GetPingValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(15);
    }
}
