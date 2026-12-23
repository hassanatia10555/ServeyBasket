using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Linq.Expressions;

namespace SurveyBasket.Infrastructure.Services.AuthenticationService
{
    public class RoleManager(
        RoleManager<ApplicationRole> roleManager,
        IApplicationDbContext context) : IRoleManager
    {
        public async Task<ApplicationRole> GetRoleAsync(string roleId)
            => await roleManager.FindByIdAsync(roleId) ?? null!;

        public async Task<IList<ApplicationRole>> ListRolesAsync(CancellationToken cancellationToken)
            => await roleManager.Roles.ToListAsync(cancellationToken);
        public async Task<IdentityResult> CreateRoleAsync(ApplicationRole role)
            => await roleManager.CreateAsync(role);

        public async Task<IdentityResult> DeleteRoleAsync(ApplicationRole role)
            => await roleManager.DeleteAsync(role);

        public async Task<IdentityResult> UpdateRoleAsync( ApplicationRole role)
            => await roleManager.UpdateAsync(role);

        public async Task<IEnumerable<IdentityRoleClaim<string>>> GetRoleClaimsAsync(ApplicationRole role)
            => await context.Set<IdentityRoleClaim<string>>()
                .Where(c => c.RoleId == role.Id)
                .ToListAsync();

        public async Task<IEnumerable<IdentityRoleClaim<string>>> GetClaimsAsync()
            => await context.Set<IdentityRoleClaim<string>>().ToListAsync();

        public async Task<IEnumerable<ApplicationRole>> FindAllAsync(
        Expression<Func<ApplicationRole, bool>> expression,
        CancellationToken cancellationToken = default)
        {
            return await roleManager.Roles
                .Where(expression)
                .ToListAsync(cancellationToken);
        }
        public async Task<ApplicationRole?> FindAsync(
        Expression<Func<ApplicationRole, bool>> expression,
        CancellationToken cancellationToken = default)
        {
            return await roleManager.Roles
                .Where(expression)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task AssignClaimsToRole(
            IEnumerable<IdentityRoleClaim<string>> claims,
            CancellationToken cancellationToken = default)
        {
            await context.Set<IdentityRoleClaim<string>>().AddRangeAsync(claims);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IdentityResult> UpdateRoleAsync(ApplicationRole role, CancellationToken cancellationToken)
        {
            var result = await roleManager.UpdateAsync(role);
            await context.SaveChangesAsync(cancellationToken);

            return result;
        }

        public async Task<IdentityResult> DeleteRoleAsync(ApplicationRole role, CancellationToken cancellationToken)
        {
            return await roleManager.DeleteAsync(role);
        }

        public async Task DeletePermissionsFromRole(
            ApplicationRole role, IEnumerable<IdentityRoleClaim<string>> claims, CancellationToken cancellationToken = default)
        {
            await context.Set<IdentityRoleClaim<string>>()
                .Where(c => c.RoleId == role.Id && 
                claims.Select(claim => claim.ClaimValue)
                .Contains(c.ClaimValue))
                .ExecuteDeleteAsync(cancellationToken);
        }
    }
}
