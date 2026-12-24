namespace Senswave.DataSources.Application.Brokers.Sessions.GetSessionsV2;

public class GetSessionsV2Validator : AbstractValidator<GetSessionsV2Query>
{
    public GetSessionsV2Validator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();

        RuleFor(x => x.BrokerId)
            .NotEmpty();

        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1);

        RuleFor(x => x.Size)
            .GreaterThanOrEqualTo(1);
    }
}
