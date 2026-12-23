namespace SurveyBasket.Application.Contracts.Roles
{
    public record RoleRequest(
        string Name,
        bool IsDefault,
        IList<string> Permissions
        );
}
