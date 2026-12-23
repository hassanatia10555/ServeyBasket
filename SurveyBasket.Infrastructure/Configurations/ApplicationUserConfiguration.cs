namespace SurveyBasket.Infrastructure.Configurations
{
    public class ApplicationUserConfiguration
        :IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.ToTable("Users", "Auth");

            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);

            builder
                .OwnsMany(x => x.RefreshTokens, rt =>
                {
                    rt.ToTable("RefreshTokens" , "Auth");

                    rt.WithOwner()
                      .HasForeignKey("UserId");

                    rt.Property(rt => rt.Token)
                      .IsRequired()
                      .HasMaxLength(500);

                    rt.Property(x => x.CreatedAt)
                      .IsRequired();

                    rt.Property(x => x.RevokedOn);                     
                });

            // Seed the default admin user
            var adminUser =
                new ApplicationUser
            {
                Id = DefaultUsers.AdminId,
                FirstName = "Survey Basket",
                LastName = "Admin",
                UserName = DefaultUsers.AdminEmail,
                NormalizedUserName = DefaultUsers.AdminEmail.ToUpper(),
                Email = DefaultUsers.AdminEmail,
                NormalizedEmail = DefaultUsers.AdminEmail.ToUpper(),
                EmailConfirmed = true,
                SecurityStamp = DefaultUsers.Securitystamp,
                ConcurrencyStamp = DefaultUsers.Concurrencystamp,
                PasswordHash = DefaultUsers.AdminPasswordHash
            };

            builder.HasData(adminUser);
        }
    }
}
