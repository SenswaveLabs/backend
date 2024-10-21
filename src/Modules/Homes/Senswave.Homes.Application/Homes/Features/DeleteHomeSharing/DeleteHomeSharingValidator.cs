using System.Data;
using FluentValidation;

namespace Senswave.Homes.Application.Homes.Features.DeleteHomeSharing;

public class DeleteHomeSharingValidator: AbstractValidator<DeleteHomeSharingCommand>
{
   public DeleteHomeSharingValidator()
   {
      RuleFor(x => x.UserId)
         .NotEmpty();

      RuleFor(x => x.HomeSharingId)
         .NotEmpty();
   } 
}