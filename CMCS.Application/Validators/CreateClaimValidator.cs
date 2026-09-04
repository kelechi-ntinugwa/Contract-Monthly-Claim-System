using CMCS.Application.ViewModels;
using FluentValidation;

namespace CMCS.Application.Validators;

public class CreateClaimValidator : AbstractValidator<CreateClaimViewModel>
{
    public CreateClaimValidator()
    {
        RuleFor(x => x.HoursWorked)
            .GreaterThan(0).WithMessage("Hours worked must be greater than 0.");
            
        RuleFor(x => x.HourlyRate)
            .GreaterThan(0).WithMessage("Hourly rate must be greater than 0.");
            
        RuleFor(x => x.File)
            .NotNull().WithMessage("Please upload a supporting document.");
            
        // Note: AllowedExtensions and MaxFileSize validation is additionally handled 
        // by the custom DataAnnotations attributes on the ViewModel as per hybrid approach.
    }
}
