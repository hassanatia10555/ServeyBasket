namespace SurveyBasket.Domain.Errors
{
    public static class RoleErrors
    {
        public static readonly Error RoleNotFound
            = new(StatusCodes.Status404NotFound, "Role Not Found !..");
        public static readonly Error RoleAlreadyExists
            = new(StatusCodes.Status409Conflict, "Role Already Exists !..");
        public static readonly Error InvalidPermissions
            = new(StatusCodes.Status400BadRequest, "Invalid Permissions !..");
        public static readonly Error RoleCreationFailed
            = new(StatusCodes.Status500InternalServerError, "Role Creation Failed !..");
    }
}
