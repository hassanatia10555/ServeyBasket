namespace SurveyBasket.Infrastructure.Configurations
{
    internal class RoleClaimsConfiguration : IEntityTypeConfiguration<IdentityRoleClaim<string>>
    {       
        public void Configure(EntityTypeBuilder<IdentityRoleClaim<string>> builder)
        {
            builder.ToTable("RoleClaims", "Auth");
            var permissions = Permissions.GetAllPermissions();
            var roleClaims = new List<IdentityRoleClaim<string>>();

            for (int i = 0; i < permissions.Count; i++)
            {
                roleClaims.Add(new IdentityRoleClaim<string>
                {
                    Id = i + 1,
                    RoleId = DefaultRoles.AdminRoleId,
                    ClaimType = Permissions.Type,
                    ClaimValue = permissions[i]
                });
            }

            builder.HasData(roleClaims);
        }
    }
}
