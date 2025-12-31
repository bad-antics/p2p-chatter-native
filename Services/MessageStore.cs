using P2PChatter.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace P2PChatter.Services
{
    public class MessageStore
    {
        private static readonly string MessagesDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "P2PChatter",
            "messages"
        );

        public MessageStore()
        {
            Directory.CreateDirectory(MessagesDirectory);
        }

        /// <summary>
        /// Store a message for a conversation
        /// </summary>
        public void StoreMessage(Message message)
        {
            var conversationPath = GetConversationPath(message.ConversationId);
            var messages = LoadMessages(message.ConversationId);
            messages.Add(message);
            
            var json = JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(conversationPath, json);
        }

        /// <summary>
        /// Load all messages for a conversation
        /// </summary>
        public List<Message> LoadMessages(string conversationId)
        {
            var conversationPath = GetConversationPath(conversationId);
            
            if (!File.Exists(conversationPath))
                return new List<Message>();

            try
            {
                var json = File.ReadAllText(conversationPath);
                return JsonSerializer.Deserialize<List<Message>>(json) ?? new List<Message>();
            }
            catch
            {
                return new List<Message>();
            }
        }

        /// <summary>
        /// Get messages by conversation ID with pagination
        /// </summary>
        public List<Message> GetMessages(string conversationId, int skip = 0, int take = 50)
        {
            var messages = LoadMessages(conversationId);
            return messages.OrderBy(m => m.Timestamp)
                          .Skip(skip)
                          .Take(take)
                          .ToList();
        }

        /// <summary>
        /// Get latest messages
        /// </summary>
        public List<Message> GetLatestMessages(string conversationId, int count = 20)
        {
            var messages = LoadMessages(conversationId);
            return messages.OrderByDescending(m => m.Timestamp)
                          .Take(count)
                          .OrderBy(m => m.Timestamp)
                          .ToList();
        }

        /// <summary>
        /// Delete a specific message
        /// </summary>
        public void DeleteMessage(string conversationId, string messageId)
        {
            var messages = LoadMessages(conversationId);
            messages.RemoveAll(m => m.Id == messageId);
            
            var conversationPath = GetConversationPath(conversationId);
            var json = JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(conversationPath, json);
        }

        /// <summary>
        /// Delete entire conversation
        /// </summary>
        public void DeleteConversation(string conversationId)
        {
            var conversationPath = GetConversationPath(conversationId);
            if (File.Exists(conversationPath))
                File.Delete(conversationPath);
        }

        /// <summary>
        /// Get all conversation IDs
        /// </summary>
        public List<string> GetAllConversationIds()
        {
            if (!Directory.Exists(MessagesDirectory))
                return new List<string>();

            return Directory.GetFiles(MessagesDirectory, "*.json")
                           .Select(Path.GetFileNameWithoutExtension)
                           .ToList()!;
        }

        /// <summary>
        /// Mark messages as read
        /// </summary>
        public void MarkAsRead(string conversationId, List<string> messageIds)
        {
            var messages = LoadMessages(conversationId);
            foreach (var messageId in messageIds)
            {
                var message = messages.FirstOrDefault(m => m.Id == messageId);
                if (message != null)
                    message.IsRead = true;
            }
            
            var conversationPath = GetConversationPath(conversationId);
            var json = JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(conversationPath, json);
        }

        /// <summary>
        /// Get unread message count
        /// </summary>
        public int GetUnreadCount(string conversationId)
        {
            var messages = LoadMessages(conversationId);
            return messages.Count(m => !m.IsRead && !m.IsSentByMe);
        }

        /// <summary>
        /// Clear all messages (for testing or privacy)
        /// </summary>
        public void ClearAllMessages()
        {
            if (Directory.Exists(MessagesDirectory))
            {
                foreach (var file in Directory.GetFiles(MessagesDirectory))
                {
                    File.Delete(file);
                }
            }
        }

        /// <summary>
        /// Export conversation to JSON file
        /// </summary>
        public void ExportConversation(string conversationId, string exportPath)
        {
            var messages = LoadMessages(conversationId);
            var json = JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(exportPath, json);
        }

        /// <summary>
        /// Search messages by content
        /// </summary>
        public List<Message> SearchMessages(string conversationId, string searchTerm)
        {
            var messages = LoadMessages(conversationId);
            return messages.Where(m => m.Content.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                          .OrderBy(m => m.Timestamp)
                          .ToList();
        }

        private string GetConversationPath(string conversationId)
        {
            return Path.Combine(MessagesDirectory, $"{conversationId}.json");
        }
    }
}
