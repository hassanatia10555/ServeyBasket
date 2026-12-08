namespace SurveyBasket.Application.Contracts.Account.ResetPassword
{
    public record ResetPasswordRequest(
        string Email,
        string Token,
        string NewPassword
    );
}
