namespace NotificationService.Model
{
    public class GoogleSettingModel
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string RefreshToken { get; set; }
        public string EmailSender { get; set; }
        public string RedirectUri { get; set; }
    }
}
