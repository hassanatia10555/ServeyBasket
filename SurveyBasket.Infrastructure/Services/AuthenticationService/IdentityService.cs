using Mapster;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace SurveyBasket.Infrastructure.Services.AuthenticationService
{
    public class IdentityService(
    SignInManager<ApplicationUser> signInManager,
    UserManager<ApplicationUser> userManager) : IIdentityService
    {

        public async Task<SignInResult> PasswordSignInAsync(
            ApplicationUser user,
            string password,
            bool isPersistent,
            bool lockoutOnFailure)
            =>await signInManager.PasswordSignInAsync(
                user, password, isPersistent, lockoutOnFailure);

        public async Task<IdentityResult> CreateAsync(
            ApplicationUser user,
            string password , CancellationToken cancellationToken)
            =>await userManager.CreateAsync(user, password);

        public async Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken)
            =>await userManager.FindByEmailAsync(email);

        public async Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken)
            =>await userManager.FindByIdAsync(userId);

        public async Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
            => await userManager.UpdateAsync(user);

        public async Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken)
            =>await userManager.DeleteAsync(user);

        public async Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user, CancellationToken cancellationToken)
            =>await userManager.GenerateEmailConfirmationTokenAsync(user);

        public async Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token, CancellationToken cancellationToken)
            =>await userManager.ConfirmEmailAsync(user, token);

        public async Task<bool> IsEmailConfirmedAsync(ApplicationUser user, CancellationToken cancellationToken)
            =>await userManager.IsEmailConfirmedAsync(user);

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync(CancellationToken cancellationToken)
            => await userManager.Users.ToListAsync(cancellationToken);

        public async Task<IEnumerable<ApplicationUser>> FindAllAsync(
                Expression<Func<ApplicationUser, bool>> expression,
                CancellationToken cancellationToken = default)
        {
                return await userManager.Users
                    .Where(expression)
                    .ToListAsync(cancellationToken);
        }
        public async Task<TFilter?> FindAsync<TFilter>(
                Expression<Func<ApplicationUser, bool>> expression,
                CancellationToken cancellationToken = default)
        {
            return await userManager.Users
                .Where(expression)
                .ProjectToType<TFilter>()
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<int> ExecuteUpdateAsync(
            Expression<Func<ApplicationUser, bool>> expression,
            Action<UpdateSettersBuilder<ApplicationUser>> setters,
            CancellationToken cancellationToken = default)
        {
            return await userManager.Users
                .Where(expression)
                .ExecuteUpdateAsync(setters, cancellationToken);
        }

        public async Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user, CancellationToken cancellationToken)
           => await userManager.GeneratePasswordResetTokenAsync(user);

        public async Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword, CancellationToken cancellationToken)
            => await userManager.ResetPasswordAsync(user, token, newPassword);

        public async Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword, CancellationToken cancellationToken)
            => await userManager.ChangePasswordAsync(user, currentPassword, newPassword);

        public async Task<IEnumerable<string>> GetRolesAsync(ApplicationUser user)
            => await userManager.GetRolesAsync(user);
        public async Task<IdentityResult> AssignToRoleAsync(ApplicationUser user, string role)
            => await userManager.AddToRoleAsync(user, role);
    }
}
