namespace AuthService.Model
{
    public class LoginResult
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }

        public LoginResult() { }
        public LoginResult(int userId, string userName, string accessToken, string refreshToken)
        {
            UserId = userId;
            UserName = userName;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
        }
    }
}
