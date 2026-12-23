namespace SurveyBasket.Domain.Interfaces
{
    public interface IUserManager
    {
        public Task<IEnumerable<string>> GetRolesAsync(ApplicationUser user);
        public Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role);
    }
}
