using AuthService.Model;
using AuthService.Repositories;
using AuthService.Security;
using Azure.Core;

namespace AuthService.Services
{
    public class AuthServiceFC
    {
        private readonly IAuthRepository _authRepository;
        private readonly ILogger<AuthServiceFC> _logger;
        private readonly AccesToken _accessToken;
        private readonly RefreshToken _refreshToken;

        public AuthServiceFC(IAuthRepository authRepository, ILogger<AuthServiceFC> logger, AccesToken accessToken, RefreshToken refreshToken)
        {
            _authRepository = authRepository;
            _logger = logger;
            _accessToken = accessToken;
            _refreshToken = refreshToken;
        }

        public async Task<bool> RegisterAsync(UsersModel user)
        {
            try
            {
                if (await _authRepository.UserExistsAsync(user.UserName))
                {
                    _logger.LogWarning("User already exists: {UserName}", user.UserName);
                    return false;
                }
                bool isRegistered = await _authRepository.RegisterAsync(user);
                if (isRegistered)
                {
                    _logger.LogInformation("User registered successfully: {UserName}", user.UserName);
                    return true;
                }
                else
                {
                    _logger.LogError("Registration failed for user: {UserName}", user.UserName);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for user: {UserName}", user.UserName);
                return false;
            }
        }

        public async Task<LoginResult> LoginAsync(UsersModel user)
        {
            try
            {
                var loggedInUser = await _authRepository.LoginAsync(user);
                if (loggedInUser == null)
                {
                    _logger.LogWarning("Login failed for user: {UserName}", user.UserName);
                    return null;
                }
                string accessToken = await _accessToken.GenerateAccessToken(loggedInUser);
                string refreshToken = await _refreshToken.GenerateRefreshToken();
                _logger.LogInformation("User logged in successfully: {UserName}", user.UserName);
                LoginResult result = new LoginResult
                {
                    UserId = loggedInUser.UserId,
                    UserName = loggedInUser.UserName,
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for user: {UserName}", user.UserName);
                return null;
            }
        }

        public async Task<bool> UserExistsAsync(string userName)
        {
            try
            {
                return await _authRepository.UserExistsAsync(userName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking if user exists: {UserName}", userName);
                return false;
            }

        }
    }
}