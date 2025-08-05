using AuthService.Model;
using AuthService.Repositories;
using AuthService.Security;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;

namespace AuthService.Services
{
    public class GoogleService
    {
        private readonly HttpClient _httpClient;
        private readonly GoogleModel _googleConfig;
        private readonly AccesToken _accessToken;
        private readonly RefreshToken _refreshToken;
        private readonly ILogger<GoogleService> _logger;
        private readonly IAuthRepository _authRepository;

        public GoogleService(IHttpClientFactory httpClientFactory, IOptions<GoogleModel> googleOptions, ILogger<GoogleService> logger, IAuthRepository authRepository, AccesToken accesToken, RefreshToken refresh)
        {
            _httpClient = httpClientFactory.CreateClient();
            _googleConfig = googleOptions.Value;
            _logger = logger;
            _authRepository = authRepository;
            _accessToken = accesToken;
            _refreshToken = refresh;
        }

        public async Task<string> GetAccessTokenAsync(string code)
        {
            var requestContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("client_id", _googleConfig.ClientId),
                new KeyValuePair<string, string>("client_secret", _googleConfig.ClientSecret),
                new KeyValuePair<string, string>("redirect_uri", _googleConfig.RedirectUri),
                new KeyValuePair<string, string>("grant_type", "authorization_code")
            });

            var response = await _httpClient.PostAsync("https://oauth2.googleapis.com/token", requestContent);
            var content = await response.Content.ReadAsStringAsync();
            var json = JObject.Parse(content);
            return json["access_token"]?.ToString();
        }

        public async Task<JObject> GetGoogleUserInfoAsync(string accessToken)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v2/userinfo");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            return JObject.Parse(content);
        }

        public async Task<GoogleLoginResult> GoogleCallBack(string code)
        {
            var accessToken = await GetAccessTokenAsync(code);
            var userInfo = await GetGoogleUserInfoAsync(accessToken);
            if (userInfo == null)
            {
                _logger.LogError("Failed to retrieve user information from Google.");
                return null;
            }
            string email = userInfo["email"]?.ToString();
            string userName = userInfo["name"]?.ToString();
            var existingUser = await _authRepository.GetUserbyEmail(email);
            if (existingUser == null)
            {
                UsersModel newUser = new UsersModel
                {
                    UserName = userName,
                    Email = email,
                    Password = ""
                };
                var registrationResult = await _authRepository.RegisterAsync(newUser);
                if (!registrationResult)
                {
                    _logger.LogError("Failed to register new user: {UserName}", userName);
                    return null;
                }
                existingUser = newUser;
            }
            var jwt = await _accessToken.GenerateAccessToken(existingUser);
            var refreshToken = await _refreshToken.GenerateRefreshToken();
            GoogleLoginResult result = new GoogleLoginResult
            {
                AccessToken = jwt,
                RefreshToken = refreshToken,
                UserName = existingUser.UserName,
                Email = existingUser.Email
            };
            return result;
        }
    }
}
