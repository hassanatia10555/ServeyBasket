namespace SurveyBasket.Infrastructure.Configurations
{
    public class ApplicationRoleConfiguration 
        : IEntityTypeConfiguration<ApplicationRole>
    {
        public void Configure(EntityTypeBuilder<ApplicationRole> builder)
        {
            builder.ToTable("Roles", "Auth");

            builder.HasData([
                new ApplicationRole
                {
                    Id = DefaultRoles.AdminRoleId,
                    Name = DefaultRoles.AdminRole,
                    NormalizedName = DefaultRoles.AdminRole.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.AdminRoleConcurrencyStamp,
                    IsDefault = false,
                    IsDeleted = false
                },
                new ApplicationRole
                {
                    Id = DefaultRoles.MemberRoleId,
                    Name = DefaultRoles.MemberRole,
                    NormalizedName = DefaultRoles.MemberRole.ToUpper(),
                    ConcurrencyStamp = DefaultRoles.MemberRoleConcurrencyStamp,
                    IsDefault = true,
                    IsDeleted = false
                }                
                ]
            );
        }
    }
}
