using Microsoft.AspNetCore.Identity;
using SurveyBasket.Domain.Constants;

namespace SurveyBasket.Application.Services
{
    public class RoleService(
        IRoleManager roleManager) : IRoleService
    {
        public async Task<Result<RoleResponse>> GetRoleAsync(string roleId)
        {
            if (await roleManager.GetRoleAsync(roleId) is not { } role)
                return Result.Failure<RoleResponse>(RoleErrors.RoleNotFound);

            var roleClaims = await roleManager.GetRoleClaimsAsync(role);

            var permissions = roleClaims.Where(c => c.ClaimType == Permissions.Type)
                .Select(c => c.ClaimValue)
                .ToList();

            return Result.Success(new RoleResponse(role.Id, role.Name!, role.IsDeleted, role.IsDefault, permissions));
        }
        public async Task<IList<RoleResponse>> ListRolesAsync(CancellationToken cancellationToken, bool? isDisabled = false)
        {
            var roles = await roleManager.FindAllAsync(
                r => (!r.IsDefault &&(!r.IsDeleted || r.IsDeleted == isDisabled)), cancellationToken);

            var permissions = await roleManager.GetClaimsAsync();
            var result = new List<RoleResponse>();

            foreach (var role in roles)
            {
                var roleClaims = permissions.Where(c => c.RoleId == role.Id && c.ClaimType == Permissions.Type)
                    .Select(c => c.ClaimValue)
                    .ToList();
                result.Add(new RoleResponse(role.Id, role.Name!, role.IsDeleted, role.IsDefault, roleClaims!));
            }

            return result;
        }
        public async Task<Result<RoleResponse>> CreateRoleAsync(RoleRequest request, CancellationToken cancellationToken)
        {
            if (await roleManager.FindAsync(r => r.Name == request.Name, cancellationToken) is not null)
                return Result.Failure<RoleResponse>(RoleErrors.RoleAlreadyExists);

            var allowedPermissions = Permissions.GetAllPermissions();

            if (request.Permissions.Except(allowedPermissions).Any())
                return Result.Failure<RoleResponse>(RoleErrors.InvalidPermissions);

            var role = new ApplicationRole
            {
                Name = request.Name,
                ConcurrencyStamp = Guid.NewGuid().ToString(),
            };

            var roleResult = await roleManager.CreateRoleAsync(role);

            if (roleResult.Succeeded)
            {
                var claims = request.Permissions.Select(permission => new IdentityRoleClaim<string>
                {
                    RoleId = role.Id,
                    ClaimType = Permissions.Type,
                    ClaimValue = permission
                });

                await roleManager.AssignClaimsToRole(claims, cancellationToken);
                return Result.Success(new RoleResponse(role.Id, role.Name!, role.IsDeleted, role.IsDefault, request.Permissions));
            }
            else
            {
                return Result.Failure<RoleResponse>(RoleErrors.RoleCreationFailed);
            }
        }
        public async Task<Result> UpdateRoleAsync(string roleId, RoleRequest request, CancellationToken cancellationToken)
        {
            if(await roleManager.GetRoleAsync(roleId) is not { } role)
                return Result.Failure(RoleErrors.RoleNotFound);

            if (await roleManager.FindAsync(r => r.Name == request.Name, cancellationToken) is not null)
                return Result.Failure(RoleErrors.RoleAlreadyExists);

            var allowedPermissions = Permissions.GetAllPermissions();

            if (request.Permissions.Except(allowedPermissions).Any())
                return Result.Failure(RoleErrors.InvalidPermissions);

            role.Name = request.Name;
            role.IsDefault = request.IsDefault;

            var updateResult = await roleManager.UpdateRoleAsync(role, cancellationToken);

            if(updateResult.Succeeded)
            {
                var currentPermissions = (await roleManager.GetRoleClaimsAsync(role))
                    .Where(c => c.ClaimType == Permissions.Type)
                    .Select(c => c.ClaimValue)
                    .ToList();

                var permissionsToAdd = request.Permissions.Except(currentPermissions)
                    .Select(permission => new IdentityRoleClaim<string>
                    {
                        RoleId = role.Id,
                        ClaimType = Permissions.Type,
                        ClaimValue = permission
                    });

                var permissionsToRemove = (await roleManager.GetRoleClaimsAsync(role))
                    .Where(c => c.ClaimType == Permissions.Type && !request.Permissions.Contains(c.ClaimValue!))
                    .ToList();

                await roleManager.DeletePermissionsFromRole(role, permissionsToRemove, cancellationToken);
                await roleManager.AssignClaimsToRole(permissionsToAdd, cancellationToken);
                return Result.Success();
            }
            else
            {
                return Result.Failure(RoleErrors.RoleCreationFailed);
            }
        }
        public async Task<Result> ToggleStatusAsync(string roleId, CancellationToken cancellationToken)
        {
            if(await roleManager.GetRoleAsync(roleId) is not { } role)
                return Result.Failure(RoleErrors.RoleNotFound);

            role.IsDeleted = !role.IsDeleted;
            await roleManager.UpdateRoleAsync(role, cancellationToken);

            return Result.Success();
        }
    }
}
