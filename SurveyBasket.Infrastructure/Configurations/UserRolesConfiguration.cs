namespace SurveyBasket.Infrastructure.Configurations
{
    internal class UserRolesConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.ToTable("UserRoles", "Auth");
            builder.HasData(
                new IdentityUserRole<string>
                {
                    RoleId = DefaultRoles.AdminRoleId,
                    UserId = DefaultUsers.AdminId
                }
            );
        }
    }
}
