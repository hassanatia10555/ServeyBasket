using Microsoft.AspNetCore.Identity.Data;
using SurveyBasket.Domain.Constants;

namespace SurveyBasket.Application.Contracts.Auth.ResetPassword;
public class ResetPasswordRequestValidator : AbstractValidator<ResetPaswordRequest>
{
    public ResetPasswordRequestValidator()
    {
        RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters long.")
            .Matches(RegexPatterns.Password)
            .WithMessage(@"Password must contain at least one uppercase letter, 
                                            one lowercase letter, one digit, and one special character.");

        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Pleas enter current password !");
    }
}