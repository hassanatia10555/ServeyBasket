namespace SurveyBasket.Application.Interfaces
{
    public interface IRoleService
    {
        public Task<Result<RoleResponse>> GetRoleAsync(string roleId);
        public Task<IList<RoleResponse>> ListRolesAsync( CancellationToken cancellationToken, bool? isDisabled = false);
        public Task<Result<RoleResponse>> CreateRoleAsync(RoleRequest request, CancellationToken cancellationToken);
        public Task<Result> UpdateRoleAsync(string roleId, RoleRequest request, CancellationToken cancellationToken);
        public Task<Result> ToggleStatusAsync(string roleId, CancellationToken cancellationToken);
    }
}
