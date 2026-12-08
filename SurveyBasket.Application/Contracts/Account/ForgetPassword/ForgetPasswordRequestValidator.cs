using SurveyBasket.Application.Contracts.Account.UserInformation;
using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.Application.Contracts.Account.ForgetPassword
{
    public class ForgetPasswordRequestValidator : AbstractValidator<ForgetPasswordRequest>
    {
        public ForgetPasswordRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email address.");
        }
    }
}
