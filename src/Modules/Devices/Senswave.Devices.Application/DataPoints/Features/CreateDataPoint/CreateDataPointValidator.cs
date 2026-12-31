namespace Senswave.Devices.Application.DataPoints.Features.CreateDataPoint;

public class CreateDataPointValidator : AbstractValidator<CreateDataPointCommand>
{
    private const int MaxTopicLength = 1024;

    // One or more names with a single slash between them, without wildcards. Topics that start with $
    // belong to the broker.
    private const string PlainTopic = @"^(?!\$)[^\p{C}/#+*]+(/[^\p{C}/#+*]+)*\z";

    public CreateDataPointValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.HomeId)
            .NotEmpty();

        RuleFor(x => x.Topic)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(MaxTopicLength)
            .Matches(PlainTopic);
    }
}
