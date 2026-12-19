using FluentValidation;
using Senswave.Automations.Domain.Entities;
using System.Text.Json;

namespace Senswave.Automations.Domain.Results.Types.Operation;

public class OperationResultValidator : AbstractValidator<(AutomationResult Entity, OperationResultConfiguration Configuration)>
{
    public OperationResultValidator()
    {
        RuleFor(x => x.Entity.OperationId).NotNull().NotEqual(Guid.Empty);
        RuleFor(x => x.Configuration.Value).NotNull().Must(IsBoundedValue);
    }

    // A single text, number or boolean; text no longer than a Text operation accepts.
    private static bool IsBoundedValue(JsonValue? value) => value?.GetValueKind() switch
    {
        JsonValueKind.String => value.GetValue<string>().Length <= AutomationValueLimits.MaxTextLength,
        JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => true,
        _ => false
    };
}
