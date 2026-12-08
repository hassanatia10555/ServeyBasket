using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.Application.Contracts.Account.UserInformation
{
    public class UpdateUserInformationRequestValidator : AbstractValidator<UpdateUserInformationRequest>
    {
        public UpdateUserInformationRequestValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.");

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Invalid email address.");
        }
    }
}
