using Microsoft.Extensions.Configuration;
using NotificationService.Model;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NotificationService.Services
{
    public class GmailSender
    {
        private readonly IConfiguration _config;
        private readonly string _clientId;
        private readonly string _clientSecret;
        private readonly string _refreshToken;
        private readonly string _emailSender;

        public GmailSender(IConfiguration config)
        {
            _config = config;
            _clientId = _config["GoogleAuth:ClientId"];
            _clientSecret = _config["GoogleAuth:ClientSecret"];
            _refreshToken = _config["GoogleAuth:RefreshToken"];
            _emailSender = _config["GoogleAuth:EmailSender"];
        }

        public async Task SendEmailAsync(string emailTo, string subject, string body)
        {
            string accessToken = await GetAccessTokenAsync();

            var rawMessage = CreateRawMessage(_emailSender, emailTo, subject, body);

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var json = JsonSerializer.Serialize(new { raw = rawMessage });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://gmail.googleapis.com/gmail/v1/users/me/messages/send", content); // gửi mail

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Gửi mail thất bại: {error}");
            }
        }
        // // Lấy access token từ refresh token
        private async Task<string> GetAccessTokenAsync()
        {
            var values = new Dictionary<string, string>
            {
                { "client_id", _clientId },
                { "client_secret", _clientSecret },
                { "refresh_token", _refreshToken },
                { "grant_type", "refresh_token" }
            };

            using var client = new HttpClient();
            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync("https://oauth2.googleapis.com/token", content);
            var responseString = await response.Content.ReadAsStringAsync();

            var json = JsonSerializer.Deserialize<GoogleTokenResponseModel>(responseString);
            return json?.AccessToken ?? throw new Exception("Không lấy được access token");
        }

        private string CreateRawMessage(string from, string to, string subject, string body)
        {
            var message = $"From: {from}\r\n" +
                          $"To: {to}\r\n" +
                          $"Subject: {subject}\r\n" +
                          "Content-Type: text/html; charset=utf-8\r\n\r\n" +
                          $"{body}";

            var bytes = Encoding.UTF8.GetBytes(message);
            return Convert.ToBase64String(bytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        
    }
}
