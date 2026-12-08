namespace SurveyBasket.Application.Contracts.Auth.ResetPassword;

public record ResetPaswordRequest(
    string Email,
    string CurrentPassword,
    string NewPassword
); 