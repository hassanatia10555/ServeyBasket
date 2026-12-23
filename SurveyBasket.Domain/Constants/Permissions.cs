namespace SurveyBasket.Domain.Constants
{
    public class Permissions
    {
        public static string Type { get; } = "permissions";

        public const string Polls_Create = "Polls.Create";
        public const string Polls_Read = "Polls.Read";
        public const string Polls_Update = "Polls.Update";
        public const string Polls_Delete = "Polls.Delete";

        public const string Questions_Create = "Questions.Create";
        public const string Questions_Read = "Questions.Read";
        public const string Questions_Update = "Questions.Update";
        public const string Questions_Delete = "Questions.Delete";

        public const string Users_Create = "Users.Create";
        public const string Users_Read = "Users.Read";
        public const string Users_Update = "Users.Update";

        public const string Roles_Create = "Roles.Create";
        public const string Roles_Read = "Roles.Read";
        public const string Roles_Update = "Roles.Update";

        public const string Results_Read = "Answers.Read";

        public static IReadOnlyList<string> GetAllPermissions() =>
            typeof(Permissions)
                .GetFields()
                .Where(f => f.IsLiteral && !f.IsInitOnly)
                .Select(f => (string)f.GetRawConstantValue()!)
                .ToList();
    }
}
