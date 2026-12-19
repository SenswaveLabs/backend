using FluentValidation;

namespace Senswave.Automations.Domain.Conditions.Types.Boolean;

/// <summary>
/// The value is a required true or false, enforced when the configuration is read.
/// </summary>
public class BooleanConditionValidator : AbstractValidator<BooleanConditionConfiguration>;
