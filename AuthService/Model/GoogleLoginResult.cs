namespace AuthService.Model
{
    public class GoogleLoginResult
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public string Email { get; set; }
        public string UserName { get; set; }

        public GoogleLoginResult(string accessToken, string refreshToken, string email, string userName)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            Email = email;
            UserName = userName;
        }
        public GoogleLoginResult()
        {
        }
    }
}
