using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace SurveyBasket.Domain.Interfaces
{
    public interface IIdentityService
    {
        Task<Microsoft.AspNetCore.Identity.SignInResult> PasswordSignInAsync(
            ApplicationUser user,
            string password,
            bool isPersistent,
            bool lockoutOnFailure);

        Task<IdentityResult> CreateAsync(ApplicationUser user,string password , CancellationToken cancellationToken);
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync( CancellationToken cancellationToken);
        Task<ApplicationUser?> FindByEmailAsync(string email, CancellationToken cancellationToken);
        Task<ApplicationUser?> FindByIdAsync(string userId, CancellationToken cancellationToken);
        Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken);
        Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken);
        Task<string> GenerateEmailConfirmationTokenAsync(ApplicationUser user, CancellationToken cancellationToken);
        Task<IdentityResult> ConfirmEmailAsync(ApplicationUser user, string token, CancellationToken cancellationToken);
        Task<bool> IsEmailConfirmedAsync(ApplicationUser user, CancellationToken cancellationToken);
        Task<string> GeneratePasswordResetTokenAsync(ApplicationUser user, CancellationToken cancellationToken);
        Task<IdentityResult> ResetPasswordAsync(ApplicationUser user, string token, string newPassword, CancellationToken cancellationToken);
        Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword, CancellationToken cancellationToken);
        public Task<IEnumerable<ApplicationUser>> FindAllAsync(
                    Expression<Func<ApplicationUser, bool>> expression,
                    CancellationToken cancellationToken = default);
        public Task<TFilter> FindAsync<TFilter>(
                    Expression<Func<ApplicationUser, bool>> expression,
                    CancellationToken cancellationToken = default);
        public Task<int> ExecuteUpdateAsync(
            Expression<Func<ApplicationUser, bool>> expression,
            Action<UpdateSettersBuilder<ApplicationUser>> setters,
            CancellationToken cancellationToken = default);
    }
}
