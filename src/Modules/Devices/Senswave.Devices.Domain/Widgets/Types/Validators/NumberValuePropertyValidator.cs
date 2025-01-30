using FluentValidation;
using FluentValidation.Validators;
using Senswave.Devices.Domain.Operations.Enums;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Senswave.Devices.Domain.Widgets.Types.Validators;

public class NumberValuePropertyValidator<T> : PropertyValidator<T, JsonNode> where T : BaseWidget
{
    public override string Name => "NumberValueValidator";

    public override bool IsValid(ValidationContext<T> context, JsonNode value)
    {
        if (context.InstanceToValidate.OperationType != OperationType.NumberValue)
            return true;

        var valueKind = value.GetValueKind();

        if (valueKind == JsonValueKind.Number)
            return true;

        return false;
    }
}
