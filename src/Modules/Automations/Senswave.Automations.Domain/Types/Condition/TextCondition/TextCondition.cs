using Senswave.Abstractions.Resulting;
using Senswave.Automations.Domain.Extensions;
using System.Text.Json.Serialization;

namespace Senswave.Automations.Domain.Types.Condition.TextCondition;

public class TextCondition: BaseCondition
{
    [JsonPropertyName("requiredValue")]
    public string? RequiredValue { get; set; }
    
    public override bool CheckCondition(string operationPayload)
    {
        return operationPayload == RequiredValue;
    }

    public override async Task<Result> Validate(CancellationToken cancellationToken)
    {
        var validator = new TextConditionValidator();
        var validationResult = await validator.ValidateAsync(this, cancellationToken);
        
        if (!validationResult.IsValid)
            return validationResult.ToResult();

        return Result.Success();
    }
}
