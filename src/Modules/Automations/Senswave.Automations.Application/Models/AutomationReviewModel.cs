using Senswave.Automations.Domain.Entities;
using Senswave.Automations.Domain.Enums;

namespace Senswave.Automations.Application.Models;

public class AutomationReviewModel
{
    public bool RequiresReview { get; set; }

    public string Type { get; set; } = nameof(AutomationReviewType.None);

    public string Description { get; set; } = string.Empty;

    public static AutomationReviewModel ToDto(Automation automation) => new()
    {
        RequiresReview = automation.ReviewType != AutomationReviewType.None,
        Type = automation.ReviewType.ToString(),
        Description = automation.ReviewDescription
    };
}
