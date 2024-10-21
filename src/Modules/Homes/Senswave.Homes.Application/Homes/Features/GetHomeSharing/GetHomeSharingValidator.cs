using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.GetHomeSharing;

public class GetHomeSharingValidator : AbstractValidator<GetHomeSharingQuery>
{
    public GetHomeSharingValidator()
    {
        RuleFor(x => x.HomeId)
            .NotEmpty();
        
        RuleFor(x => x.UserId)
            .NotEmpty();
    }    
}