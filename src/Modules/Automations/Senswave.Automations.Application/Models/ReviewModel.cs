using Senswave.Automations.Domain.Enums;
using Senswave.Automations.Domain.Extensions;
using Senswave.Automations.Domain.Reviews;

namespace Senswave.Automations.Application.Models;

public class ReviewModel
{
    public bool RequiresReview { get; set; }

    public string Type { get; set; } = nameof(AutomationReviewType.None);

    public string Description { get; set; } = string.Empty;

    public static ReviewModel ToDto(AutomationReview review) => new()
    {
        RequiresReview = review.Type is not AutomationReviewType.None,
        Type = review.Type.ToString(),
        Description = review.ToDescription()
    };
}
