using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Domain.Operations.Enums;
using Senswave.Devices.Domain.Widgets.Types.Base;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Validators;

public class BooleanValuePropertyValidator<T> : PropertyValidator<T, JsonNode> where T : BaseWidget
{
    public override string Name => "BooleanValueValidator";

    public override bool IsValid(ValidationContext<T> context, JsonNode value)
    {
        if (context.InstanceToValidate.OperationType != OperationType.BooleanValue)
            return true;

        var valueKind = value.GetValueKind();

        if (valueKind == JsonValueKind.True)
            return true;

        if (valueKind == JsonValueKind.False)
            return true;

        return false;
    }
}
