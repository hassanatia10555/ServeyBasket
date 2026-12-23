using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyBasket.Application.Contracts.Roles;
using SurveyBasket.Domain.Constants;

namespace SurveyBasket.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles =DefaultRoles.AdminRole)]
    public class RolesController(IRoleService roleService) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var result = await roleService.GetRoleAsync(id);

            return result.IsSuccess ? Ok(result) : result.ToProblem();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken, [FromQuery] bool? isDisabled)
        {
            var result = await roleService.ListRolesAsync(cancellationToken, isDisabled);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RoleRequest request, CancellationToken cancellationToken)
        {
            var result = await roleService.CreateRoleAsync(request, cancellationToken);

            return result.IsSuccess ? CreatedAtAction(nameof(Get),result.Value.Id) : result.ToProblem();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] string id, [FromBody] RoleRequest request, CancellationToken cancellationToken)
        {
            var result = await roleService.UpdateRoleAsync(id, request, cancellationToken);

            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPut("toggle-status/{id}")]
        public async Task<IActionResult> ToggleStatus([FromRoute] string id , CancellationToken cancellationToken)
        {
            var result = await roleService.ToggleStatusAsync(id, cancellationToken);

            return result.IsSuccess ? NoContent(): result.ToProblem();
        }
    }
}
