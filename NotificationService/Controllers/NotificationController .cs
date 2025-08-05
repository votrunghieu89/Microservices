using Microsoft.AspNetCore.Mvc;
using NotificationService.Model;
using NotificationService.Services;

namespace NotificationService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly GmailSender _gmailSender;

        public NotificationController(GmailSender gmailSender, IConfiguration config)
        {
            _gmailSender = gmailSender;
            _config = config;
        }

        //[HttpPost("send-task")]
        //public async Task<IActionResult> SendEmail([FromBody] NotificationModel model)
        //{
        //    await _gmailSender.SendEmailAsync(
        //        model.EmailTo,
        //        model.NotificationTitle,
        //        model.NotificationContent
        //    );
        //    return Ok("✅ Email sent successfully.");
        //}
        // Lấy RefreshToken của người gửi 
        [HttpGet("authorize")]
        public IActionResult GoogleAuth()
        {
            var redirectUri = "https://localhost:7265/api/Notification/callback";
            var clientId = _config["GoogleAuth:ClientId"];
            var scope = "https://www.googleapis.com/auth/gmail.send";

            var authUrl = $"https://accounts.google.com/o/oauth2/v2/auth?" +
                          $"response_type=code&client_id={clientId}&redirect_uri={redirectUri}&" +
                          $"scope={scope}&access_type=offline&prompt=consent";
            Console.WriteLine($"🔗 Redirecting to: {authUrl}");
          
            return Redirect(authUrl);
        }

        [HttpGet("callback")]
        public async Task<IActionResult> Callback(string code)
        {
            var clientId = _config["GoogleAuth:ClientId"];
            var clientSecret = _config["GoogleAuth:ClientSecret"];
            var redirectUri = _config["GoogleAuth:RedirectUri"];

            var values = new Dictionary<string, string>
    {
        { "code", code },
        { "client_id", clientId },
        { "client_secret", clientSecret },
        { "redirect_uri", redirectUri },
        { "grant_type", "authorization_code" }
    };

            using var client = new HttpClient();
            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync("https://oauth2.googleapis.com/token", content);
            var responseString = await response.Content.ReadAsStringAsync();

            return Ok(responseString); // Trong này chứa access_token + refresh_token
        }
    }
}
