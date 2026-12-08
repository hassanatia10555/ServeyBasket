using System;
using System.Collections.Generic;
using System.Text;

namespace SurveyBasket.Application.Contracts.Account.ChangePassword
{
    public record ChangePasswordRequest(
        string CurrentPassword,
        string NewPassword
    );
}
