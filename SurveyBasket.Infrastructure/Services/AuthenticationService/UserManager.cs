namespace SurveyBasket.Infrastructure.Services.AuthenticationService
{
    public class UserManager (UserManager<ApplicationUser> userManager) : IUserManager
    {
        public async Task<IEnumerable<string>> GetRolesAsync(ApplicationUser user)
            => await userManager.GetRolesAsync(user);

        public async Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role)
            => await userManager.AddToRoleAsync(user, role);
    }
}
