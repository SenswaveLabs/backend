using FluentValidation;
using Senswave.Infrastructure.Validation;
using Senswave.Shared.Entities;

namespace Senswave.Devices.Application.Dashboards.Features.CreateDashboard;

public class CreateDashboardValidator : AbstractValidator<CreateDashboardCommand>
{
    public CreateDashboardValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.Name)
            .Length(AllowedLengths.Names.MinLength, AllowedLengths.Names.MaxLength)
            .StandardCharacterSetWithSpace()
            .When(x => !string.IsNullOrWhiteSpace(x.Name));

        RuleFor(x => x.Icon)
            .StandardCharacterSet()
            .MaximumLength(AllowedLengths.Icons.MaxLength);
    }
}