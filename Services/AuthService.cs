using P2PChatter.Models;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace P2PChatter.Services
{
    public class AuthService
    {
        private static readonly string UsersFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "P2PChatter",
            "users.json"
        );

        private static readonly Random random = new Random();
        private const string UsernameChars = "abcdefghijklmnopqrstuvwxyz0123456789";
        private const string PasswordChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";

        public AuthService()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(UsersFilePath)!);
        }

        /// <summary>
        /// Generates a random 6-character username
        /// Total combinations: 36^6 = 2,176,782,336 (~2.2 billion)
        /// </summary>
        public string GenerateUsername()
        {
            return new string(Enumerable.Range(0, 6)
                .Select(_ => UsernameChars[random.Next(UsernameChars.Length)])
                .ToArray());
        }

        /// <summary>
        /// Generates a secure 16-character password
        /// Includes uppercase, lowercase, numbers, and special characters
        /// </summary>
        public string GeneratePassword()
        {
            return new string(Enumerable.Range(0, 16)
                .Select(_ => PasswordChars[random.Next(PasswordChars.Length)])
                .ToArray());
        }

        /// <summary>
        /// Hash password using SHA256 for storage
        /// </summary>
        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Register a new user with auto-generated credentials
        /// </summary>
        public (bool success, User? user, string? error) Register()
        {
            try
            {
                var username = GenerateUsername();
                var password = GeneratePassword();
                
                var user = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Username = username,
                    Password = HashPassword(password),
                    CreatedAt = DateTime.Now,
                    IsOnline = true,
                    Status = "Online"
                };

                // Generate encryption keys
                var encryptionService = new EncryptionService();
                var (publicKey, privateKey) = encryptionService.GenerateKeyPair();
                user.PublicKey = publicKey;
                user.PrivateKey = privateKey;

                SaveUser(user);
                
                return (true, user, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Register user with custom credentials
        /// </summary>
        public (bool success, User? user, string? error) Register(string username, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                    return (false, null, "Username must be at least 3 characters");

                if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                    return (false, null, "Password must be at least 8 characters");

                var user = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Username = username,
                    Password = HashPassword(password),
                    CreatedAt = DateTime.Now,
                    IsOnline = true,
                    Status = "Online"
                };

                var encryptionService = new EncryptionService();
                var (publicKey, privateKey) = encryptionService.GenerateKeyPair();
                user.PublicKey = publicKey;
                user.PrivateKey = privateKey;

                SaveUser(user);
                
                return (true, user, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Login with username and password
        /// </summary>
        public (bool success, User? user, string? error) Login(string username, string password)
        {
            try
            {
                var user = LoadUser();
                if (user == null)
                    return (false, null, "No user found. Please register first.");

                var hashedPassword = HashPassword(password);
                if (user.Username != username || user.Password != hashedPassword)
                    return (false, null, "Invalid username or password");

                user.IsOnline = true;
                user.Status = "Online";
                SaveUser(user);

                return (true, user, null);
            }
            catch (Exception ex)
            {
                return (false, null, ex.Message);
            }
        }

        /// <summary>
        /// Logout current user
        /// </summary>
        public void Logout()
        {
            var user = LoadUser();
            if (user != null)
            {
                user.IsOnline = false;
                user.Status = "Offline";
                SaveUser(user);
            }
        }

        /// <summary>
        /// Get current logged-in user
        /// </summary>
        public User? GetCurrentUser()
        {
            return LoadUser();
        }

        /// <summary>
        /// Check if user exists
        /// </summary>
        public bool UserExists()
        {
            return File.Exists(UsersFilePath);
        }

        private void SaveUser(User user)
        {
            var json = JsonSerializer.Serialize(user, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(UsersFilePath, json);
        }

        private User? LoadUser()
        {
            if (!File.Exists(UsersFilePath))
                return null;

            var json = File.ReadAllText(UsersFilePath);
            return JsonSerializer.Deserialize<User>(json);
        }
    }
}
