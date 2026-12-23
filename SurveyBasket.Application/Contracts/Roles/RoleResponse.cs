namespace SurveyBasket.Application.Contracts.Roles
{
    public record RoleResponse(
        string Id,
        string Name,
        bool IsDeleted,
        bool IsDefault,
        IList<string> Permissions
    );
}
