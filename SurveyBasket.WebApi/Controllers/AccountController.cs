using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SurveyBasket.Application.Contracts.Account.ChangePassword;
using SurveyBasket.Application.Contracts.Account.ForgetPassword;
using SurveyBasket.Application.Contracts.Account.ResetPassword;
using SurveyBasket.Application.Contracts.Account.UserInformation;
using SurveyBasket.Domain.Interfaces;

namespace SurveyBasket.WebApi.Controllers
{
    [Route("me")]
    [ApiController]
    [Authorize]
    public class AccountController(IAccountService userService,
        ICurrentUserService currentUser) : ControllerBase
    {
        private readonly IAccountService _accountService = userService;
        private readonly ICurrentUserService _currentUser = currentUser;

        [HttpGet]
        public async Task<IActionResult> Info(CancellationToken cancellationToken)
        {
            var result = await _accountService
                .GetUserInformationAsync(_currentUser.UserId!, cancellationToken);

            return result.IsSuccess ? Ok(result) : result.ToProblem();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateUserInformation(UpdateUserInformationRequest request, CancellationToken cancellationToken)
        {
            var result = await _accountService
                .UpdateUserInformationAsync(_currentUser.UserId!, request, cancellationToken);

            return result.IsSuccess ? Ok(result) : result.ToProblem();
        }
        [HttpPut]
        [Route("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
        {
            var result = await _accountService
                .ChangePasswordAsync(_currentUser.UserId!, request, cancellationToken);

            return result.IsSuccess ? Ok(result) : result.ToProblem();
        }
        [HttpPut]
        [Route("forget-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest request, CancellationToken cancellationToken)
        {
            var result = await _accountService.SendResetPasswordEmailAsync(request, cancellationToken);

            return result.IsSuccess ? Ok(result) : result.ToProblem();
        }
        [HttpPut]
        [Route("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request, CancellationToken cancellationToken)
        {
            var result = await _accountService.ResetPasswordAsync(request, cancellationToken);
            return result.IsSuccess ? Ok(result) : result.ToProblem();
        }
    }
}
