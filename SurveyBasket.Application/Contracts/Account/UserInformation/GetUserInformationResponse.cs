namespace SurveyBasket.Application.Contracts.Account.UserInformation
{
    public record GetUserInformationResponse(
        string FirstName,
        string LastName,
        string Email,
        string UserName
    );
}
