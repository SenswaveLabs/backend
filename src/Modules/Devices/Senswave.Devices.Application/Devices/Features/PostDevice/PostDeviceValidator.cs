using FluentValidation;

namespace Senswave.Devices.Application.Devices.Features.PostDevice;

public class PostDeviceValidator: AbstractValidator<PostDeviceCommand>
{

    public PostDeviceValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty();
        
        RuleFor(x => x.HomeId)
            .NotEmpty();
        
        RuleFor(x => x.Icon)
            .NotEmpty();
        
        RuleFor(x => x.Name)
            .NotEmpty()
            .Length(1, 50);
    }
    
}