namespace SurveyBasket.Application.Contracts.Account.UserInformation
{
    public record UpdateUserInformationRequest(
        string FirstName,
        string LastName,
        string? Email
    );
}
