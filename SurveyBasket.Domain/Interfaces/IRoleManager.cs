using System.Linq.Expressions;
using System.Security.Claims;

namespace SurveyBasket.Domain.Interfaces
{
    public interface IRoleManager
    {
        public Task<ApplicationRole> GetRoleAsync(string roleId);
        public Task<IList<ApplicationRole>> ListRolesAsync(CancellationToken cancellation);
        public Task<IdentityResult> CreateRoleAsync(ApplicationRole role);
        public Task<IdentityResult> UpdateRoleAsync(ApplicationRole role);
        public Task<IdentityResult> DeleteRoleAsync(ApplicationRole role);
        public Task<IEnumerable<IdentityRoleClaim<string>>> GetRoleClaimsAsync(ApplicationRole role);
        public Task<IEnumerable<IdentityRoleClaim<string>>> GetClaimsAsync();
        public Task<IEnumerable<ApplicationRole>> FindAllAsync(
             Expression<Func<ApplicationRole, bool>> expression,
             CancellationToken cancellationToken = default);

        public Task<ApplicationRole?> FindAsync(
             Expression<Func<ApplicationRole, bool>> expression,
             CancellationToken cancellationToken = default);
        public Task AssignClaimsToRole(
             IEnumerable<IdentityRoleClaim<string>> claims,
             CancellationToken cancellationToken = default);

        public Task<IdentityResult> UpdateRoleAsync(ApplicationRole role, CancellationToken cancellationToken);

        public Task<IdentityResult> DeleteRoleAsync(ApplicationRole role, CancellationToken cancellationToken);
        public Task DeletePermissionsFromRole(
            ApplicationRole role,
            IEnumerable<IdentityRoleClaim<string>> claims,
            CancellationToken cancellationToken = default);
    }
}
