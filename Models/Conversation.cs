using System;
using System.Collections.ObjectModel;

namespace P2PChatter.Models
{
    public class Conversation
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ParticipantId { get; set; } = string.Empty;
        public string ParticipantUsername { get; set; } = string.Empty;
        public ObservableCollection<Message> Messages { get; set; } = new();
        public DateTime LastMessageTime { get; set; } = DateTime.Now;
        public string LastMessage { get; set; } = "No messages yet";
        public int UnreadCount { get; set; }
        public bool IsActive { get; set; }
        public bool IsEncrypted { get; set; } = true;

        public string StatusIndicator => IsActive ? "●" : "○";
        public string EncryptionIndicator => IsEncrypted ? "🔒" : "🔓";
    }
}
