namespace SurveyBasket.Application.Contracts.TemplateModels
{
    public record PasswordResetEmailTemplateModel(
      string UserName,
      string ResetPasswordLink,
      string ApplicationName
    );
}
