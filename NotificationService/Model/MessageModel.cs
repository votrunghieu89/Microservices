using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace NotificationService.Model
{
    public class MessageModel
    {
        [JsonPropertyName("ListID")]
        public int ListID { get; set; }
        [JsonPropertyName("ListTittle")]
        public string ListTittle { get; set; }
        [JsonPropertyName("ListDescription")]
        public string ListDescription { get; set; }
        [JsonPropertyName("IsDone")]
        public bool IsDone { get; set; }
        [JsonPropertyName("ExpriteTime")]
        public DateTime ExpriteTime { get; set; }
        [JsonPropertyName("UserId")]
        public int UserId { get; set; }
    }
}

