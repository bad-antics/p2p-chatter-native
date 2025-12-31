using System;

namespace P2PChatter.Models
{
    public class Message
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ConversationId { get; set; } = string.Empty;
        public string SenderId { get; set; } = string.Empty;
        public string SenderUsername { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public bool IsEncrypted { get; set; } = true;
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }
        public bool IsSentByMe { get; set; }
        public string Type { get; set; } = "text"; // text, system, file

        public string FormattedTime => Timestamp.ToString("HH:mm");
        public string FormattedDate => Timestamp.ToString("MMM dd, yyyy");
    }
}
