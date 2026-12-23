using Hangfire;
using Microsoft.AspNetCore.Identity;
using SurveyBasket.Application.Contracts.TemplateModels;
using SurveyBasket.Application.Interfaces.NotificationService.Abstractions;
using SurveyBasket.Domain.Constants;

namespace SurveyBasket.Application.Services
{
    public class AuthService(
          IJwtProvider jwtProvider,
          IRefreshTokenService refreshTokenService,
          IMapper mapper,
          ILogger<AuthService> logger,
          IIdentityService identityService,
          INotificationSenderFactory notificationSender,
          IMessageBodyBuilderFactory confirmationEmailMessage,
          IApplicationDbContext context,
          IRoleManager roleManager,
          IUserManager userManager
          ) : IAuthService
    {
        private readonly IJwtProvider _jwtProvider = jwtProvider;
        private readonly IRefreshTokenService _refreshTokenServise = refreshTokenService;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<AuthService> _logger = logger;
        private readonly IIdentityService _identityService = identityService;
        private readonly INotificationSenderFactory _notificationSenderFactory = notificationSender;
        private readonly IMessageBodyBuilderFactory _confirmationEmailMessageFactory = confirmationEmailMessage;
        private readonly IApplicationDbContext _context = context;
        private readonly IRoleManager _roleManager = roleManager;
        private readonly IUserManager _userManager = userManager;

        public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // check user 
            if (await _identityService.FindByEmailAsync(request.Email, cancellationToken) is not ApplicationUser user)
                return Result.Failure<LoginResponse>(UserErrors.IvalidCredentials);

            // validate pass 
            var result = await _identityService.PasswordSignInAsync(
                user, request.Password, false, false);

            // generate Jwt token
            if (result.Succeeded)
            {
                (IEnumerable<string> roles, IEnumerable<string> permissions) =
                    await GetRolesAndPermissionsAsync(user, cancellationToken);

                var jwtToken = _jwtProvider.GenerateJwtToken(user, roles, permissions);

                // generate refresh token 
                var refreshToken
                            = await _refreshTokenServise.AssignRefreshTokenAsync(user, cancellationToken);

                if (refreshToken is null)
                    return Result.Failure<LoginResponse>(UserErrors.IvalidCredentials);

                // return token
                var objToReturn = new LoginResponse(
                    user.Id, user.Email!, request.Password,
                    jwtToken.Token, jwtToken.Expiration,
                    refreshToken.Value.token, refreshToken.Value.expirationOn);

                return Result.Success(objToReturn);
            }
            return Result.Failure<LoginResponse>(
                result.IsNotAllowed ? UserErrors.EmailNotConfirmed : UserErrors.UserNotFound);
        }
        public async Task<Result> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await _identityService.FindByEmailAsync(request.Email, cancellationToken) is not null)
                return Result.Failure(UserErrors.DuplicatedEmail);

            var user = _mapper.Map<ApplicationUser>(request);

            var result = await _identityService.CreateAsync(user, request.Password, cancellationToken);

            if (result.Succeeded)
            {
                // generate email confirmation token

                var code = await _identityService.GenerateEmailConfirmationTokenAsync(user, cancellationToken);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                _logger.LogInformation(
                    "User registered successfully. User ID: {UserId} \n, Email: {Email}\n Code: {Code}",
                    user.Id, user.Email, code);

                await SendConfirmationEmailAsync(user);

                return Result.Success();
            }

            return Result.Failure(UserErrors.IvalidCredentials);
        }
        public async Task<Result> ResendConfirmationEmailAsync(ResendConfirmationEmailRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // check email exists 
            if (await _identityService.FindByEmailAsync(request.Email, cancellationToken) is not ApplicationUser user)
                return Result.Success(); //  we return success even if the user is not found.

            if (user.EmailConfirmed)
                return Result.Failure(UserErrors.DuplicatedConfirmation);

            // generate email confirmation token
            var code = await _identityService.GenerateEmailConfirmationTokenAsync(user, cancellationToken);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

            _logger.LogInformation(
                "Confirmation Email Accepted successfully. User ID: {UserId} \n, Email: {Email}\n Code: {Code}",
                user.Id, user.Email, code);

            // send email
            await SendConfirmationEmailAsync(user);

            return Result.Success();
        }
        public async Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await _identityService.FindByIdAsync(request.UserId, cancellationToken) is not ApplicationUser user)
                return Result.Failure(UserErrors.InvalidCode);

            if (user.EmailConfirmed)
                return Result.Failure(UserErrors.DuplicatedConfirmation);

            var code = request.Code;

            try
            {
                code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.Code));
            }
            catch (FormatException ex)
            {
                _logger.LogError(ex, "Error decoding confirmation code for user {UserId}", request.UserId);
                return Result.Failure(UserErrors.InvalidCode);
            }

            var result = await _identityService.ConfirmEmailAsync(user, code, cancellationToken);

            if (result.Succeeded)
            {
                _logger.LogInformation(
                    "Email confirmed successfully. User ID: {UserId} \n, Email: {Email}",
                    user.Id, user.Email);

                await _userManager.AddToRoleAsync(user, DefaultRoles.MemberRole);

                return Result.Success();
            }

            return Result.Failure(UserErrors.InvalidCode);
        }
        public async Task<Result<RefreshTokenResponse>> GetRefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // validate jwt token   
            var userId = _jwtProvider.ValidateJwtToken(request.OldJwtToken);

            if (userId is null)
                return Result.Failure<RefreshTokenResponse>(UserErrors.InvalidJwtToken);

            // validate refresh token 
            var applicationUser =
                        await _refreshTokenServise.ValidateRefreshTokenAsync(userId,
                                                                            request.OldRefreshToken,
                                                                                  cancellationToken);

            if (applicationUser is null)
                return Result.Failure<RefreshTokenResponse>(UserErrors.InvalidRefreshToken);

            // revoke old refresh token 
            var isRevoked = await _refreshTokenServise.RevokeRefreshTokenAsync(userId,
                                                                             request.OldRefreshToken,
                                                                                   cancellationToken);

            if (!isRevoked)
                return Result.Failure<RefreshTokenResponse>(UserErrors.RevokingToken);

            // create new tokens 
            (IEnumerable<string> roles, IEnumerable<string> permissions) =
                await GetRolesAndPermissionsAsync(applicationUser, cancellationToken);

            var newJwtToken = _jwtProvider.GenerateJwtToken(applicationUser, roles, permissions);

            var newRefreshToken =
                                 await _refreshTokenServise.AssignRefreshTokenAsync(applicationUser,
                                                                                          cancellationToken);

            // return tokens
            var objToReturn = new RefreshTokenResponse
            (
                 newRefreshToken!.Value.token,
                 newRefreshToken.Value.expirationOn,
                newJwtToken.Token,
                newJwtToken.Expiration
            );

            return Result.Success(objToReturn);
        }
        public async Task<Result> RevokeRefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // validate jwt token   
            var userId = _jwtProvider.ValidateJwtToken(request.OldJwtToken);

            if (userId is null)
                return Result.Failure<RefreshTokenResponse>(UserErrors.InvalidRefreshToken);

            var isRevoked = await _refreshTokenServise.RevokeRefreshTokenAsync(userId!,
                                                                request.OldRefreshToken,
                                                                      cancellationToken);
            if (!isRevoked)
                return Result.Failure(UserErrors.RevokingToken);

            return Result.Success();
        }
        private async Task SendConfirmationEmailAsync(ApplicationUser user)
        {
            var messageBuilder =
                _confirmationEmailMessageFactory.Create<ConfirmationEmailTemplateModel>(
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
        private async Task<(IEnumerable<string> Roles, IEnumerable<string> Permissions)> GetRolesAndPermissionsAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            var userPermissions = (
                from r in await _context.Set<ApplicationRole>().ToListAsync(cancellationToken)
                join rc in await _context.Set<IdentityRoleClaim<string>>().ToListAsync(cancellationToken)
                on r.Id equals rc.RoleId
                where userRoles.Contains(r.Name)
                select rc.ClaimValue
                )
                .Distinct()
                .ToList();

            return (userRoles, userPermissions);
        }
    }
}