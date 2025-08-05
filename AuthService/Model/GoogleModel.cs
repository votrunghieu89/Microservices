namespace AuthService.Model
{
    public class GoogleModel
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }

        public string RedirectUri { get; set; }

        public GoogleModel(string clientId, string clientSecret, string redirectUri)
        {
            ClientId = clientId;
            ClientSecret = clientSecret;
            RedirectUri = redirectUri;
        }
        public GoogleModel()
        {
          
        }
    }
}
