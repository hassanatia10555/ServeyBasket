using SurveyBasket.Application.Contracts.Account.ChangePassword;
using SurveyBasket.Application.Contracts.Account.ForgetPassword;
using SurveyBasket.Application.Contracts.Account.ResetPassword;
using SurveyBasket.Application.Contracts.Account.UserInformation;

namespace SurveyBasket.Application.Interfaces
{
    public interface IAccountService
    {
        Task<Result<GetUserInformationResponse>> GetUserInformationAsync(string userId, CancellationToken cancellationToken);
        Task<Result> UpdateUserInformationAsync(string userId, UpdateUserInformationRequest request, CancellationToken cancellationToken );
        Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken cancellationToken );
        Task<Result> SendResetPasswordEmailAsync(ForgetPasswordRequest request, CancellationToken cancellationToken );
        Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken );
    }
}
