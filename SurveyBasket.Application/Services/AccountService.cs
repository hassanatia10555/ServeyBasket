using Hangfire;
using Microsoft.AspNetCore.Identity;
using SurveyBasket.Application.Contracts.Account.ChangePassword;
using SurveyBasket.Application.Contracts.Account.ForgetPassword;
using SurveyBasket.Application.Contracts.Account.ResetPassword;
using SurveyBasket.Application.Contracts.Account.UserInformation;
using SurveyBasket.Application.Contracts.TemplateModels;
using SurveyBasket.Application.Interfaces.NotificationService.Abstractions;
using SurveyBasket.Domain.Constants;

namespace SurveyBasket.Application.Services
{
    internal class AccountService(
        IIdentityService identity,
        INotificationSenderFactory notificationSender,
        IMessageBodyBuilderFactory confirmationEmailMessage,
        ILogger<AccountService> logger) : IAccountService
    {
        private readonly IIdentityService _identity = identity;
        private readonly INotificationSenderFactory _notificationSenderFactory = notificationSender;
        private readonly IMessageBodyBuilderFactory _EmailMessageFactory = confirmationEmailMessage;
        private readonly ILogger<AccountService> _logger = logger;

        public async Task<Result<GetUserInformationResponse>> GetUserInformationAsync(string userId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var result = await _identity.FindAsync<GetUserInformationResponse>
                (x => x.Id == userId, cancellationToken);

            return Result.Success(result);
        }
        public async Task<Result> UpdateUserInformationAsync(string userId, UpdateUserInformationRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _identity.FindByIdAsync(userId, cancellationToken);

            if (request.Email is not null && user?.Email != request.Email)
            {
                if (await _identity.FindByEmailAsync(request.Email, cancellationToken) is not null)
                {
                    return Result.Failure(UserErrors.DuplicatedEmail);
                }
            }

            // in all cases we will send confirmation email to the user to confirm his email address

            // generate email confirmation token

            var code = await _identity.GenerateEmailConfirmationTokenAsync(user!, cancellationToken);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            _logger.LogInformation(
                "Information of user updated successfully. User ID: {UserId} \n, Email: {Email}\n Code: {Code}",
                user!.Id, user.Email, code);

            await SendConfirmationEmailAsync(user!);

            await _identity.ExecuteUpdateAsync(
                x => x.Id == userId,
                setters => setters
                    .SetProperty(user => user.EmailConfirmed, false)
                    .SetProperty(user => user.FirstName, request.FirstName)
                    .SetProperty(user => user.LastName, request.LastName)
                    .SetProperty(user => user.Email, request.Email)
                    .SetProperty(user => user.NormalizedEmail, request.Email!.ToUpper()), cancellationToken);

            return Result.Success();
        }
        public async Task<Result> ChangePasswordAsync(string userId, ChangePasswordRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _identity.FindByIdAsync(userId, cancellationToken);

            var result = await _identity.ChangePasswordAsync(
                user!, request.CurrentPassword, request.NewPassword, cancellationToken);

            return Result.Success();
        }
        public async Task<Result> SendResetPasswordEmailAsync(ForgetPasswordRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await _identity.FindByEmailAsync(request.Email, cancellationToken) is not ApplicationUser user)
                return Result.Success(); // To avoid user enumeration, we return success even if the email does not exist in the system.

            if (!user.EmailConfirmed)
                return Result.Failure(UserErrors.EmailNotConfirmed);

            // Generate password reset token
            var token = await _identity.GeneratePasswordResetTokenAsync(user, cancellationToken);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

            _logger.LogInformation(
                "Password reset email sent successfully. User ID: {UserId} \n, Email: {Email}\n Token: {Token}",
                user.Id, user.Email, token);

            // Send password reset email
            await SendPasswordResetEmailAsync(user, token);

            return Result.Success();
        }
        public async Task<Result> ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await _identity.FindByEmailAsync(request.Email, cancellationToken) is not ApplicationUser user)
                return Result.Failure(UserErrors.UserNotFound);

            IdentityResult result;

            try
            { 
                var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Token));
                result = await _identity.ResetPasswordAsync(user, decodedToken, request.NewPassword, cancellationToken);
            }
            catch (FormatException ex)
            {
                _logger.LogError(ex, "Error occurred while decoding token for user with email: {Email}", request.Email);
                return Result.Failure(UserErrors.InvalidCode);
            }

            return result.Succeeded ? Result.Success() : Result.Failure(UserErrors.ChangePasswordFailed);
        }
        private async Task SendConfirmationEmailAsync(ApplicationUser user)
        {
            var messageBuilder =
                _EmailMessageFactory.Create<ConfirmationEmailTemplateModel>(
    NotificationChannel.Email, NotificationMessageType.ConfirmationEmail);

            var message = messageBuilder.Build(
                new ConfirmationEmailTemplateModel(
                    $"{user.FirstName} {user.LastName}",
                    "confirmation-link",
                    "Survey Basket",
                    2026));

            var notificationSender =
                _notificationSenderFactory.Create(NotificationChannel.Email);

            BackgroundJob.Enqueue(() => notificationSender.SendAsync(user.Email!,
                message
                , "✅ Confirmation Email"));

            await Task.CompletedTask;
        }
        private async Task SendPasswordResetEmailAsync(ApplicationUser user, string token)
        {
            var messageBuilder =
               _EmailMessageFactory.Create<PasswordResetEmailTemplateModel>(
   NotificationChannel.Email, NotificationMessageType.PasswordResetEmail);

            var message = messageBuilder.Build(
                new PasswordResetEmailTemplateModel(
                    $"{user.FirstName} {user.LastName}",
                    "Reset-Password-Link",
                    "Survey Basket"));

            var notificationSender =
                _notificationSenderFactory.Create(NotificationChannel.Email);

            BackgroundJob.Enqueue(() => notificationSender.SendAsync(user.Email!,
    message
    , "✅ Password Reset Email"));

            await Task.CompletedTask;
        }
    }
}
